using Domain.Entities.Lookups;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;

namespace Tests.Infrastructure.Repositories
{
    [Collection("DatabaseCollection")]
    public class RiskTypeRepositoryTests
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public RiskTypeRepositoryTests(SqlServerFixture fixture)
        {
            var csb = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(fixture.Container.GetConnectionString())
            {
                InitialCatalog = "PIPMS_RiskTypeRepoTestDb"
            };
            _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(csb.ConnectionString).Options;
        }

        [Fact]
        public async Task AddAndRetrieve_ShouldPersistAndReturnRiskType()
        {
            using var context = new AppDbContext(_options);
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();

            var repository = new RiskTypeRepository(context);
            var entity = new RiskType(Guid.NewGuid(), "Extreme", Guid.NewGuid());

            await repository.AddAsync(entity);
            await context.SaveChangesAsync();

            var retrieved = await repository.GetByIdAsync(entity.Id);
            retrieved.Should().NotBeNull();
            retrieved!.Name.Should().Be("Extreme");
        }
    }
}