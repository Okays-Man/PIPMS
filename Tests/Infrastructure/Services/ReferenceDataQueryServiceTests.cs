using Domain.Entities.Lookups;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;

namespace Tests.Infrastructure.Services
{
    [Collection("DatabaseCollection")]
    public class ReferenceDataQueryServiceTests
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public ReferenceDataQueryServiceTests(SqlServerFixture fixture)
        {
            var csb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(fixture.Container.GetConnectionString())
            {
                InitialCatalog = "PIPMS_RefDataServiceTestDb"
            };
            _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(csb.ConnectionString).Options;
        }

        [Fact]
        public async Task GetReferenceDataAsync_ShouldFetchAllLookupTypes()
        {
            using var context = new AppDbContext(_options);
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();

            var pId = Guid.NewGuid();
            context.Provinces.Add(new Province(pId, "TestProvinceXYZ", Guid.NewGuid()));
            context.Districts.Add(new District(Guid.NewGuid(), pId, "TestDistrictXYZ", Guid.NewGuid()));
            context.PropertyTypes.Add(new PropertyType(Guid.NewGuid(), "TestPropertyTypeXYZ", Guid.NewGuid()));
            await context.SaveChangesAsync();

            var service = new ReferenceDataQueryService(context);
            var result = await service.GetReferenceDataAsync();

            result.Provinces.Should().Contain(p => p.Name == "TestProvinceXYZ");
            result.Districts.Should().Contain(d => d.Name == "TestDistrictXYZ");
            result.PropertyTypes.Should().Contain(pt => pt.Name == "TestPropertyTypeXYZ");

            result.Provinces.Should().NotBeEmpty();
            result.Districts.Should().NotBeEmpty();
            result.Municipalities.Should().NotBeEmpty();
            result.PropertyTypes.Should().NotBeEmpty();
            result.ConstructionTypes.Should().NotBeEmpty();
            result.RiskTypes.Should().NotBeEmpty();
        }
    }
}