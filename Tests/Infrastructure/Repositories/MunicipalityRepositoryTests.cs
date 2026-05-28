using Domain.Entities.Lookups;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;

namespace Tests.Infrastructure.Repositories
{
    [Collection("DatabaseCollection")]
    public class MunicipalityRepositoryTests
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public MunicipalityRepositoryTests(SqlServerFixture fixture)
        {
            var csb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(fixture.Container.GetConnectionString())
            {
                InitialCatalog = "PIPMS_MunicipalityRepoTestDb"
            };
            _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(csb.ConnectionString).Options;
        }

        [Fact]
        public async Task GetPaginatedAsync_ShouldReturnFilteredMunicipalities()
        {
            using var context = new AppDbContext(_options);
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();

            var provId = Guid.NewGuid();
            context.Provinces.Add(new Province(provId, "Test Province", Guid.NewGuid()));
            var distId = Guid.NewGuid();
            context.Districts.Add(new District(distId, provId, "Test District", Guid.NewGuid()));
            await context.SaveChangesAsync();

            var repository = new MunicipalityRepository(context);
            
            await repository.AddAsync(new Municipality(Guid.NewGuid(), distId, "KTM Metro", Guid.NewGuid()));
            await repository.AddAsync(new Municipality(Guid.NewGuid(), distId, "Lalitpur Metro", Guid.NewGuid()));
            await context.SaveChangesAsync();

            var result = await repository.GetPaginatedAsync(1, 10, "KTM");

            result.TotalCount.Should().Be(1);
            result.Items.First().Name.Should().Be("KTM Metro");
        }
    }
}