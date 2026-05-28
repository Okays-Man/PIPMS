using Domain.Entities;
using Domain.ValueObjects;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;

namespace Tests.Integrations
{
    [Collection("IntegrationCollection")]
    public class TransactionalOutboxLifecycleIntegrationTests
    {
        private readonly CustomWebApplicationFactory _factory;

        public TransactionalOutboxLifecycleIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task PolicyCreation_InsertsOutboxMessage_AndBackgroundServiceProcessesIt()
        {
            using var scope = _factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await dbContext.Database.EnsureCreatedAsync();

            var policy = Policy.Create("POL-LIFE-CYCLE-99",
                new InsuredPerson("Integration Test", new PhoneNumber("9841000000"), new EmailAddress("int@test.com"), "123-456"),
                new PropertyDetails(Guid.NewGuid(), "PT", Guid.NewGuid(), "CT", 2020, 2, 2026),
                new Address(Guid.NewGuid(), "Bagmati", Guid.NewGuid(), "Kathmandu", Guid.NewGuid(), "KTM"),
                new Coordinates(27.7, 85.3), new Money(100000m), new Money(1000m),
                new RiskSnapshot(Guid.NewGuid(), "Medium"),
                new PolicyPeriod(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1)),
                Guid.NewGuid(), DateTime.UtcNow);

            dbContext.Policies.Add(policy);
            await dbContext.SaveChangesAsync();

            bool processed = false;
            for (int i = 0; i < 10; i++)
            {
                await Task.Delay(1000);

                using var checkScope = _factory.Services.CreateScope();
                var checkDb = checkScope.ServiceProvider.GetRequiredService<AppDbContext>();

                var msg = await checkDb.OutboxMessages.FirstOrDefaultAsync(m => m.Content.Contains("POL-LIFE-CYCLE-99"));
                if (msg != null && msg.ProcessedOn.HasValue)
                {
                    processed = true;
                    break;
                }
            }

            processed.Should().BeTrue("The background service should have picked up and processed the outbox message within 10 seconds.");
        }
    }
}