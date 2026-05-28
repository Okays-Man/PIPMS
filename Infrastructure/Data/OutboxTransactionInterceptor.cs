using Application.Common.Caching;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class OutboxTransactionInterceptor : DbTransactionInterceptor
    {
        private readonly ICacheService _cacheService;

        public OutboxTransactionInterceptor(ICacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public override async Task TransactionCommittedAsync(DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default)
        {
            if (eventData.Context is AppDbContext dbContext && dbContext.OutboxState != null && dbContext.OutboxState.HasPendingMessages)
            {
                await _cacheService.SetAsync(CacheKeys.OutboxPending, true, TimeSpan.FromMinutes(10), null, cancellationToken);
                dbContext.OutboxState.HasPendingMessages = false;
            }
            await base.TransactionCommittedAsync(transaction, eventData, cancellationToken);
        }

        public override Task TransactionRolledBackAsync(DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default)
        {
            if (eventData.Context is AppDbContext dbContext && dbContext.OutboxState != null)
            {
                dbContext.OutboxState.HasPendingMessages = false;
            }
            return base.TransactionRolledBackAsync(transaction, eventData, cancellationToken);
        }
    }
}