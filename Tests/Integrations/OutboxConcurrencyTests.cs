using System;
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

namespace Tests.Integrations
{
    [Collection("DatabaseCollection")]
    public class OutboxConcurrencyTests
    {
        private readonly SqlServerFixture _fixture;

        public OutboxConcurrencyTests(SqlServerFixture fixture) => _fixture = fixture;

        [Fact]
        public async Task ProcessOutboxMessages_ConcurrentExecution_ProcessesMessageOnlyOnce()
        {
            var csb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(_fixture.Container.GetConnectionString())
            {
                InitialCatalog = "PIPMS_OutboxConcurrencyTestDb"
            };

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(csb.ConnectionString)
                .Options;

            using var setupContext = new AppDbContext(options);
            await setupContext.Database.EnsureDeletedAsync();
            await setupContext.Database.EnsureCreatedAsync();

            var messageId = Guid.NewGuid();
            var policyCreatedEvent = new PolicyCreatedEvent(Guid.NewGuid(), "POL-CONCURRENCY-101", DateTime.UtcNow);
            var serializedEvent = System.Text.Json.JsonSerializer.Serialize(policyCreatedEvent);
            setupContext.OutboxMessages.Add(new OutboxMessage
            {
                Id = messageId,
                OccurredOn = DateTime.UtcNow,
                Type = "PolicyCreated",
                Content = serializedEvent
            });
            await setupContext.SaveChangesAsync();

            var services = new ServiceCollection();
            services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(csb.ConnectionString));
            services.AddSingleton(new Mock<IPublisher>().Object);
            services.AddSingleton(TimeProvider.System);

            services.AddSingleton(new Mock<ICacheService>().Object);

            var provider = services.BuildServiceProvider();

            var worker1 = new OutboxBackgroundService(provider, new Mock<ILogger<OutboxBackgroundService>>().Object);
            var worker2 = new OutboxBackgroundService(provider, new Mock<ILogger<OutboxBackgroundService>>().Object);
            var worker3 = new OutboxBackgroundService(provider, new Mock<ILogger<OutboxBackgroundService>>().Object);

            var method = typeof(OutboxBackgroundService).GetMethod("ProcessOutboxMessagesAsync", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            await Task.WhenAll(
                (Task)method!.Invoke(worker1, new object[] { CancellationToken.None })!,
                (Task)method!.Invoke(worker2, new object[] { CancellationToken.None })!,
                (Task)method!.Invoke(worker3, new object[] { CancellationToken.None })!
            );

            using var assertContext = new AppDbContext(options);
            var message = await assertContext.OutboxMessages.FindAsync(messageId);

            message.Should().NotBeNull();
            message!.ProcessedOn.Should().NotBeNull();
            message.RetryCount.Should().Be(0);
        }
    }
}