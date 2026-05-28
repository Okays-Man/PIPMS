using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Application.Common.Models;
using Domain.Common;
using Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services
{
    public class OutboxBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<OutboxBackgroundService> _logger;
        private readonly string _workerId;

        private static readonly System.Text.Json.JsonSerializerOptions DomainEventJsonOptions = new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
        };

        private static readonly Dictionary<string, Type> _eventTypes = new()
        {
            { "PolicyCreated", typeof(Domain.Events.PolicyCreatedEvent) },
            { "PolicyLocationUpdated", typeof(Domain.Events.PolicyLocationUpdatedEvent) },
            { "PolicyRenewed", typeof(Domain.Events.PolicyRenewedEvent) },
            { "PolicyRevised", typeof(Domain.Events.PolicyRevisedEvent) },
            { "TestDomainEvent", typeof(IDomainEvent) } 
        };

        public OutboxBackgroundService(IServiceProvider serviceProvider, ILogger<OutboxBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _workerId = Guid.NewGuid().ToString();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await ProcessOutboxMessagesAsync(stoppingToken);
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        private async Task ProcessOutboxMessagesAsync(CancellationToken stoppingToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var cacheService = scope.ServiceProvider.GetService<ICacheService>();

            if (cacheService != null)
            {
                var (found, hasPending) = await cacheService.TryGetAsync<bool>(CacheKeys.OutboxPending, stoppingToken);
                if (found && !hasPending) return;
            }

            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var publisher = scope.ServiceProvider.GetRequiredService<IPublisher>();
            var timeProvider = scope.ServiceProvider.GetRequiredService<TimeProvider>();

            var utcNow = timeProvider.GetUtcNow().UtcDateTime;
            var lockExpirationTime = utcNow.AddMinutes(-5);

            try
            {
                using var transaction = dbContext.Database.IsRelational()
                    ? await dbContext.Database.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted, stoppingToken)
                    : null;

                List<OutboxMessage> messages;
                
                if (dbContext.Database.IsSqlServer())
                {
                    messages = await dbContext.OutboxMessages
                        .FromSqlRaw(@"
                            SELECT TOP (20) * 
                            FROM OutboxMessages WITH (UPDLOCK, READPAST)
                            WHERE ProcessedOn IS NULL 
                              AND RetryCount < 3 
                              AND (LockedOn IS NULL OR LockedOn < {0})
                            ORDER BY OccurredOn", lockExpirationTime)
                        .ToListAsync(stoppingToken);
                }
                else if (dbContext.Database.IsRelational())
                {
                    var idsToClaim = await dbContext.OutboxMessages
                        .Where(m => m.ProcessedOn == null && m.RetryCount < 3 && (m.LockedOn == null || m.LockedOn < lockExpirationTime))
                        .OrderBy(m => m.OccurredOn)
                        .Select(m => m.Id)
                        .Take(20)
                        .ToListAsync(stoppingToken);

                    if (idsToClaim.Any())
                    {
                        await dbContext.OutboxMessages
                            .Where(m => idsToClaim.Contains(m.Id) && (m.LockedOn == null || m.LockedOn < lockExpirationTime))
                            .ExecuteUpdateAsync(s => s
                                .SetProperty(p => p.LockedOn, utcNow)
                                .SetProperty(p => p.LockedBy, _workerId), stoppingToken);

                        messages = await dbContext.OutboxMessages
                            .Where(m => idsToClaim.Contains(m.Id) && m.LockedBy == _workerId && m.LockedOn == utcNow)
                            .ToListAsync(stoppingToken);
                    }
                    else
                    {
                        messages = new List<OutboxMessage>();
                    }
                }
                else
                {
                    messages = await dbContext.OutboxMessages
                        .Where(m => m.ProcessedOn == null
                                 && m.RetryCount < 3
                                 && (m.LockedOn == null || m.LockedOn < lockExpirationTime))
                        .OrderBy(m => m.OccurredOn)
                        .Take(20)
                        .ToListAsync(stoppingToken);
                }

                if (!messages.Any())
                {
                    if (cacheService != null)
                    {
                        await cacheService.SetAsync(CacheKeys.OutboxPending, false, TimeSpan.FromMinutes(10), null, stoppingToken);
                    }
                    if (transaction != null)
                    {
                        await transaction.CommitAsync(stoppingToken);
                    }
                    return;
                }

                foreach (var message in messages)
                {
                    message.LockedOn = utcNow;
                    message.LockedBy = _workerId;
                }

                await dbContext.SaveChangesAsync(stoppingToken);
                if (transaction != null)
                {
                    await transaction.CommitAsync(stoppingToken);
                }

                var processedIds = new List<Guid>();
                var failedMessages = new List<(Guid Id, string Error)>();

                foreach (var message in messages)
                {
                    if (!_eventTypes.TryGetValue(message.Type, out var eventType))
                    {
                        failedMessages.Add((message.Id, $"Could not resolve type short name {message.Type}"));
                        continue;
                    }

                    try
                    {
                        var domainEvent = System.Text.Json.JsonSerializer.Deserialize(message.Content, eventType, DomainEventJsonOptions);
                        if (domainEvent != null)
                        {
                            var notificationType = typeof(DomainEventNotification<>).MakeGenericType(eventType);
                            var notification = Activator.CreateInstance(notificationType, domainEvent);

                            if (notification != null)
                            {
                                await publisher.Publish(notification, stoppingToken);
                            }
                        }
                        processedIds.Add(message.Id);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to process outbox message {MessageId}", message.Id);
                        failedMessages.Add((message.Id, ex.Message));
                    }
                }

                if (processedIds.Any())
                {
                    if (dbContext.Database.IsRelational())
                    {
                        await dbContext.OutboxMessages
                            .Where(m => processedIds.Contains(m.Id))
                            .ExecuteUpdateAsync(s => s
                                .SetProperty(p => p.ProcessedOn, timeProvider.GetUtcNow().UtcDateTime)
                                .SetProperty(p => p.LockedOn, (DateTime?)null)
                                .SetProperty(p => p.LockedBy, (string?)null), stoppingToken);
                    }
                    else
                    {
                        var messagesToUpdate = await dbContext.OutboxMessages
                            .Where(m => processedIds.Contains(m.Id))
                            .ToListAsync(stoppingToken);
                        foreach (var msg in messagesToUpdate)
                        {
                            msg.ProcessedOn = timeProvider.GetUtcNow().UtcDateTime;
                            msg.LockedOn = null;
                            msg.LockedBy = null;
                        }
                        await dbContext.SaveChangesAsync(stoppingToken);
                    }
                }

                foreach (var failed in failedMessages)
                {
                    if (dbContext.Database.IsRelational())
                    {
                        await dbContext.OutboxMessages
                            .Where(m => m.Id == failed.Id)
                            .ExecuteUpdateAsync(s => s
                                .SetProperty(p => p.Error, failed.Error)
                                .SetProperty(p => p.RetryCount, p => p.RetryCount + 1)
                                .SetProperty(p => p.LockedOn, (DateTime?)null)
                                .SetProperty(p => p.LockedBy, (string?)null), stoppingToken);
                    }
                    else
                    {
                        var failedMsg = await dbContext.OutboxMessages
                            .FirstOrDefaultAsync(m => m.Id == failed.Id, stoppingToken);
                        if (failedMsg != null)
                        {
                            failedMsg.Error = failed.Error;
                            failedMsg.RetryCount++;
                            failedMsg.LockedOn = null;
                            failedMsg.LockedBy = null;
                        }
                        await dbContext.SaveChangesAsync(stoppingToken);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Critical failure during outbox processing batch setup.");
            }
        }
    }
}