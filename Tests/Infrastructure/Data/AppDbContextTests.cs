using Domain.Entities;
using Domain.ValueObjects;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;

namespace Tests.Infrastructure.Data
{
    public class AppDbContextTests
    {
        [Fact]
        public async Task SaveChangesAsync_OnSavingPolicy_ShouldInterceptAndInsertOutboxMessage()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "AppDbContextOutboxTestDb")
                .Options;

            using var context = new AppDbContext(options);

            var policy = Policy.Create(
                "POL-OUTBOX-01",
                new InsuredPerson("Hari Shrestha", new PhoneNumber("9841223344"), new EmailAddress("hari@test.com"), "123-456"),
                new PropertyDetails(Guid.NewGuid(), "Res", Guid.NewGuid(), "RCC", 2022, 2, 2026),
                new Address(Guid.NewGuid(), "Bagmati", Guid.NewGuid(), "Kathmandu", Guid.NewGuid(), "KTM"),
                new Coordinates(27.7, 85.3),
                new Money(10000000m),
                new Money(15000m),
                new RiskSnapshot(Guid.NewGuid(), "Low"),
                new PolicyPeriod(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1)),
                Guid.NewGuid(),
                DateTime.UtcNow
            );

            context.Policies.Add(policy);
            await context.SaveChangesAsync();

            var outboxMessages = await context.OutboxMessages.ToListAsync();
            outboxMessages.Should().ContainSingle();

            var msg = outboxMessages.First();
            msg.Type.Should().Be("PolicyCreated");
            msg.Content.Should().Contain("POL-OUTBOX-01");
            msg.ProcessedOn.Should().BeNull();
        }
    }
}