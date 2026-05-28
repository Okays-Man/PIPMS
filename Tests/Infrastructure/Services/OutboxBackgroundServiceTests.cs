using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Domain.Events;
using Infrastructure.Data;
using Infrastructure.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using FluentAssertions;

namespace Tests.Infrastructure.Services
{
    public class OutboxBackgroundServiceTests
    {
        private readonly Mock<IPublisher> _publisherMock = new();
        private readonly Mock<ICacheService> _cacheServiceMock = new();
        private readonly Mock<ILogger<OutboxBackgroundService>> _loggerMock = new();

        [Fact]
        public async Task ProcessOutboxMessagesAsync_GracefulShutdownAndSetup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "OutboxTestDb_Graceful")
                .Options;

            using var context = new AppDbContext(options);

            var services = new ServiceCollection();
            services.AddSingleton(context);
            services.AddSingleton(_publisherMock.Object);
            services.AddSingleton(_cacheServiceMock.Object);
            services.AddSingleton(TimeProvider.System);

            var serviceProvider = services.BuildServiceProvider();

            var service = new OutboxBackgroundService(serviceProvider, _loggerMock.Object);

            using var cts = new CancellationTokenSource();
            await cts.CancelAsync();

            var act = async () => await service.StartAsync(cts.Token);
            await act.Should().NotThrowAsync();
        }

        [Fact]
        public async Task ProcessOutboxMessagesAsync_ShouldProcessPendingMessagesAndPublishEvents()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "OutboxTestDb_Execution")
                .Options;

            using var context = new AppDbContext(options);

            var policyCreatedEvent = new PolicyCreatedEvent(Guid.NewGuid(), "POL-OUTBOX-101", DateTime.UtcNow);
            var serializedEvent = JsonSerializer.Serialize(policyCreatedEvent);

            context.OutboxMessages.Add(new OutboxMessage
            {
                Id = Guid.NewGuid(),
                OccurredOn = DateTime.UtcNow,
                Type = "PolicyCreated",
                Content = serializedEvent,
                ProcessedOn = null
            });
            await context.SaveChangesAsync();

            var services = new ServiceCollection();
            services.AddSingleton(context);
            services.AddSingleton(_publisherMock.Object);
            services.AddSingleton(_cacheServiceMock.Object);
            services.AddSingleton(TimeProvider.System);

            var serviceProvider = services.BuildServiceProvider();
            var service = new OutboxBackgroundService(serviceProvider, _loggerMock.Object);

            var method = typeof(OutboxBackgroundService).GetMethod("ProcessOutboxMessagesAsync",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            method.Should().NotBeNull();
            await (Task)method!.Invoke(service, new object[] { CancellationToken.None })!;

            _publisherMock.Verify(p => p.Publish(It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Once);

            using var verificationContext = new AppDbContext(options);
            var processedMessage = await verificationContext.OutboxMessages.FirstAsync();
            processedMessage.ProcessedOn.Should().NotBeNull();
            processedMessage.Error.Should().BeNull();
            processedMessage.LockedOn.Should().BeNull();
        }
    }
}