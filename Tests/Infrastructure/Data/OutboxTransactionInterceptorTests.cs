using Application.Common.Caching;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;

namespace Tests.Infrastructure.Data
{
    [Collection("DatabaseCollection")]
    public class OutboxTransactionInterceptorTests
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public OutboxTransactionInterceptorTests(SqlServerFixture fixture)
        {
            var csb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(fixture.Container.GetConnectionString())
            {
                InitialCatalog = "PIPMS_OutboxInterceptorTestDb"
            };
            _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(csb.ConnectionString).Options;
        }

        [Fact]
        public async Task TransactionCommittedAsync_ShouldUpdateCache_WhenOutboxMessagesExist()
        {
            var cacheMock = new Mock<ICacheService>();
            var interceptor = new OutboxTransactionInterceptor(cacheMock.Object);

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>(_options)
                .AddInterceptors(interceptor);

            var outboxState = new OutboxState();
            using var context = new AppDbContext(optionsBuilder.Options, outboxState);
            
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();

            outboxState.HasPendingMessages = true;

            using var transaction = await context.Database.BeginTransactionAsync();
            await transaction.CommitAsync(); 

            cacheMock.Verify(c => c.SetAsync(CacheKeys.OutboxPending, true, It.IsAny<TimeSpan?>(), null, It.IsAny<CancellationToken>()), Times.Once);
            outboxState.HasPendingMessages.Should().BeFalse();
        }
    }
}