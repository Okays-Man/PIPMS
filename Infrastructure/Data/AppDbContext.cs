using Application.Common.Caching;
using Domain.Common;
using Domain.Entities;
using Domain.Entities.Lookups;
using Domain.Repositories;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public partial class AppDbContext : IdentityDbContext<AppUser, AppRole, Guid>, IUnitOfWork
    {
        private readonly TimeProvider _timeProvider;
        public OutboxState? OutboxState { get; }
        
        private static readonly System.Text.Json.JsonSerializerOptions DomainEventJsonOptions = new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
        };

        public AppDbContext(DbContextOptions<AppDbContext> options, OutboxState? outboxState = null, TimeProvider? timeProvider = null) : base(options) 
        { 
            OutboxState = outboxState;
            _timeProvider = timeProvider ?? TimeProvider.System; 
        }

        public DbSet<Policy> Policies => Set<Policy>();
        public DbSet<Province> Provinces => Set<Province>();
        public DbSet<District> Districts => Set<District>();
        public DbSet<Municipality> Municipalities => Set<Municipality>();
        public DbSet<PropertyType> PropertyTypes => Set<PropertyType>();
        public DbSet<ConstructionType> ConstructionTypes => Set<ConstructionType>();
        public DbSet<RiskType> RiskTypes => Set<RiskType>();
        public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var (result, hasOutboxMessages) = await SaveChangesAndDispatchEventsInternalAsync(cancellationToken);
            if (hasOutboxMessages && OutboxState != null) 
            {
                OutboxState.HasPendingMessages = true;
            }
            return result;
        }

        private async Task<(int Result, bool HasOutboxMessages)> SaveChangesAndDispatchEventsInternalAsync(CancellationToken cancellationToken)
        {
            var utcNow = _timeProvider.GetUtcNow().UtcDateTime;
            var entries = ChangeTracker.Entries<Entity>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added) { entry.Property(e => e.CreatedAt).CurrentValue = utcNow; }
                else if (entry.State == EntityState.Modified) { entry.Property(e => e.UpdatedAt).CurrentValue = utcNow; }
            }

            var entitiesWithEvents = ChangeTracker.Entries<Entity>().Select(e => e.Entity).Where(e => e.DomainEvents.Any()).ToList();
            var domainEvents = entitiesWithEvents.SelectMany(e => e.DomainEvents).ToList();

            foreach (var domainEvent in domainEvents)
            {
                OutboxMessages.Add(new OutboxMessage 
                { 
                    Id = Guid.NewGuid(), 
                    OccurredOn = domainEvent.OccurredOn, 
                    Type = domainEvent.EventType,
                    Content = System.Text.Json.JsonSerializer.Serialize(domainEvent, domainEvent.GetType(), DomainEventJsonOptions) 
                });
            }

            int result = await base.SaveChangesAsync(cancellationToken);

            foreach (var entity in entitiesWithEvents) entity.ClearDomainEvents();

            return (result, domainEvents.Any());
        }

        protected override void OnModelCreating(ModelBuilder builder) { base.OnModelCreating(builder); ConfigureFluentApi(builder); SeedData(builder); }
    }
}
