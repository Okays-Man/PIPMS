using Domain.Entities;
using Domain.ValueObjects;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Testcontainers.MsSql;
using Xunit;
using FluentAssertions;
using System;
using System.Threading.Tasks;

namespace Tests.Infrastructure.Repositories
{
    [Collection("DatabaseCollection")]
    public class PolicyRepositoryTests
    {
        private readonly SqlServerFixture _fixture;
        private readonly DbContextOptions<AppDbContext> _options;

        public PolicyRepositoryTests(SqlServerFixture fixture)
        {
            _fixture = fixture;
            var csb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(_fixture.Container.GetConnectionString())
            {
                InitialCatalog = "PIPMSRepoTestDb"
            };

            _options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(csb.ConnectionString)
                .Options;
        }

        [Fact]
        public async Task AddAsync_ShouldAddPolicyToDatabase()
        {
            using var context = new AppDbContext(_options);
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();

            var repository = new PolicyRepository(context);

            var policy = Policy.Create("TEST-123",
                new InsuredPerson("Name", new PhoneNumber("9800000000"), new EmailAddress("test@test.com"), "1"),
                new PropertyDetails(Guid.NewGuid(), "PT", Guid.NewGuid(), "CT", 2000, 1, 2026),
                new Address(Guid.NewGuid(), "P", Guid.NewGuid(), "D", Guid.NewGuid(), "M"),
                new Coordinates(0, 0), new Money(100), new Money(10),
                new RiskSnapshot(Guid.NewGuid(), "R"),
                new PolicyPeriod(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1)),
                Guid.NewGuid(), DateTime.UtcNow);

            await repository.AddAsync(policy, default);
            await context.SaveChangesAsync(default);

            var savedPolicy = await repository.GetByPolicyNumberAsync("TEST-123");
            savedPolicy.Should().NotBeNull();
            savedPolicy!.InsuredPerson.Name.Should().Be("Name");
        }
    }
}
