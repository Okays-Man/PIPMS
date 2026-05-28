using Domain.Entities;
using Domain.ValueObjects;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;

namespace Tests.Infrastructure.Services
{
    [Collection("DatabaseCollection")]
    public class PolicyReadServiceTests
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public PolicyReadServiceTests(SqlServerFixture fixture)
        {
            var csb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(fixture.Container.GetConnectionString())
            {
                InitialCatalog = "PIPMS_PolicyReadServiceTestDb"
            };
            _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(csb.ConnectionString).Options;
        }

        [Fact]
        public async Task GetStatistics_ShouldGroupAndSumPremiumsCorrectly()
        {
            using var context = new AppDbContext(_options);
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();

            context.Policies.RemoveRange(context.Policies);
            await context.SaveChangesAsync();

            var provId1 = Guid.NewGuid();
            var distId1 = Guid.NewGuid();

            var p1 = Policy.Create("P001", new InsuredPerson("A", new PhoneNumber("9841234567"), new EmailAddress("a@a.com"), "1"),
                new PropertyDetails(Guid.NewGuid(), "PT", Guid.NewGuid(), "CT", 2000, 1, 2026),
                new Address(provId1, "Bagmati", distId1, "Kathmandu", Guid.NewGuid(), "M1"),
                new Coordinates(0, 0), new Money(10000m), new Money(1000m), new RiskSnapshot(Guid.NewGuid(), "R"),
                new PolicyPeriod(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1)), Guid.NewGuid(), DateTime.UtcNow);

            var p2 = Policy.Create("P002", new InsuredPerson("B", new PhoneNumber("9841000000"), new EmailAddress("b@b.com"), "2"),
                new PropertyDetails(Guid.NewGuid(), "PT", Guid.NewGuid(), "CT", 2000, 1, 2026),
                new Address(provId1, "Bagmati", distId1, "Kathmandu", Guid.NewGuid(), "M1"),
                new Coordinates(0, 0), new Money(10000m), new Money(2500m), new RiskSnapshot(Guid.NewGuid(), "R"),
                new PolicyPeriod(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1)), Guid.NewGuid(), DateTime.UtcNow);

            context.Policies.AddRange(p1, p2);
            await context.SaveChangesAsync();

            var service = new PolicyReadService(context);

            var provStats = await service.GetStatisticsByProvinceAsync();
            var distStats = await service.GetStatisticsByDistrictAsync();

            provStats.Should().ContainSingle();
            provStats.First().GroupName.Should().Be("Bagmati");
            provStats.First().PolicyCount.Should().Be(2);
            provStats.First().TotalPremiumAmount.Should().Be(3500m);

            distStats.Should().ContainSingle();
            distStats.First().GroupName.Should().Be("Kathmandu");
            distStats.First().PolicyCount.Should().Be(2);
            distStats.First().TotalPremiumAmount.Should().Be(3500m);
        }
    }
}