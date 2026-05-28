using Domain.Entities.Lookups;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using System.Linq;

namespace Tests.Infrastructure.Repositories
{
    [Collection("DatabaseCollection")]
    public class ProvinceRepositoryTests
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public ProvinceRepositoryTests(SqlServerFixture fixture)
        {
            var csb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(fixture.Container.GetConnectionString())
            {
                InitialCatalog = "PIPMS_ProvinceRepoTestDb"
            };
            _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(csb.ConnectionString).Options;
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllProvinces()
        {
            using var context = new AppDbContext(_options);
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();

            var repository = new ProvinceRepository(context);

            await repository.AddAsync(new Province(Guid.NewGuid(), "TestProv1", Guid.NewGuid()));
            await repository.AddAsync(new Province(Guid.NewGuid(), "TestProv2", Guid.NewGuid()));
            await context.SaveChangesAsync();

            var results = await repository.GetAllAsync();

            results.Count().Should().BeGreaterThanOrEqualTo(2);
            results.Should().Contain(p => p.Name == "TestProv1");
            results.Should().Contain(p => p.Name == "TestProv2");
        }
    }
}