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
    public class DistrictRepositoryTests
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public DistrictRepositoryTests(SqlServerFixture fixture)
        {
            var csb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(fixture.Container.GetConnectionString())
            {
                InitialCatalog = "PIPMS_DistrictRepoTestDb"
            };
            _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(csb.ConnectionString).Options;
        }

        [Fact]
        public async Task AddAndRetrieve_ShouldPersistAndReturnDistrict()
        {
            using var context = new AppDbContext(_options);
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();

            var provId = Guid.NewGuid();
            context.Provinces.Add(new Province(provId, "Test Province", Guid.NewGuid()));
            await context.SaveChangesAsync();

            var repository = new DistrictRepository(context);
            var entity = new District(Guid.NewGuid(), provId, "Kathmandu", Guid.NewGuid());

            await repository.AddAsync(entity);
            await context.SaveChangesAsync();

            var retrieved = await repository.GetByIdAsync(entity.Id);
            
            retrieved.Should().NotBeNull();
            retrieved!.Name.Should().Be("Kathmandu");
            retrieved.ProvinceId.Should().Be(provId);
        }
    }
}