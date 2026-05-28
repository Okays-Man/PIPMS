using Domain.Entities.Lookups;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Tests.Integrations
{
    [Collection("IntegrationCollection")]
    public class ConcurrencyTests
    {
        private readonly CustomWebApplicationFactory _factory;

        public ConcurrencyTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task SavingConcurrently_OnSameEntity_ThrowsDbUpdateConcurrencyException()
        {
            Guid provinceId = Guid.NewGuid();

            // Setup
            using (var setupScope = _factory.Services.CreateScope())
            {
                var dbContext = setupScope.ServiceProvider.GetRequiredService<AppDbContext>();
                await dbContext.Database.EnsureCreatedAsync();

                var newProv = new Province(provinceId, "Original Name", Guid.NewGuid());
                dbContext.Provinces.Add(newProv);
                await dbContext.SaveChangesAsync();
            }

            using var scope1 = _factory.Services.CreateScope();
            using var scope2 = _factory.Services.CreateScope();

            var db1 = scope1.ServiceProvider.GetRequiredService<AppDbContext>();
            var db2 = scope2.ServiceProvider.GetRequiredService<AppDbContext>();

            var prov1 = await db1.Provinces.FindAsync(provinceId);
            var prov2 = await db2.Provinces.FindAsync(provinceId);

            prov1.Should().NotBeNull();
            prov2.Should().NotBeNull();

            // Admin 1 modifies
            prov1!.Update("Name Modified By Admin 1", Guid.NewGuid());
            await db1.SaveChangesAsync();

            // Admin 2 modifies without seeing Admin 1's changes
            prov2!.Update("Name Modified By Admin 2", Guid.NewGuid());

            Func<Task> act = async () => await db2.SaveChangesAsync();
            await act.Should().ThrowAsync<DbUpdateConcurrencyException>();
        }
    }
}