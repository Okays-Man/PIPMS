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
    public class ConstructionTypeRepositoryTests
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public ConstructionTypeRepositoryTests(SqlServerFixture fixture)
        {
            var csb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(fixture.Container.GetConnectionString())
            {
                InitialCatalog = "PIPMS_ConstructionTypeRepoTestDb"
            };
            _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(csb.ConnectionString).Options;
        }

        [Fact]
        public async Task AddAndRetrieve_ShouldPersistAndReturnConstructionType()
        {
            using var context = new AppDbContext(_options);
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();

            var repository = new ConstructionTypeRepository(context);
            var entity = new ConstructionType(Guid.NewGuid(), "Steel Frame", Guid.NewGuid());

            await repository.AddAsync(entity);
            await context.SaveChangesAsync();

            var retrieved = await repository.GetByIdAsync(entity.Id);
            
            retrieved.Should().NotBeNull();
            retrieved!.Name.Should().Be("Steel Frame");
        }

        [Fact]
        public async Task GetPaginatedAsync_ShouldReturnFilteredAndPaginatedResults()
        {
            using var context = new AppDbContext(_options);
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();

            var repository = new ConstructionTypeRepository(context);
            
            await repository.AddAsync(new ConstructionType(Guid.NewGuid(), "Concrete", Guid.NewGuid()));
            await repository.AddAsync(new ConstructionType(Guid.NewGuid(), "Wood", Guid.NewGuid()));
            await repository.AddAsync(new ConstructionType(Guid.NewGuid(), "Composite", Guid.NewGuid()));
            await context.SaveChangesAsync();

            var result = await repository.GetPaginatedAsync(1, 2, "Co");

            result.TotalCount.Should().Be(2); // Concrete, Composite
            result.Items.Should().HaveCount(2);
            result.Items.Any(x => x.Name == "Concrete").Should().BeTrue();
        }
    }
}