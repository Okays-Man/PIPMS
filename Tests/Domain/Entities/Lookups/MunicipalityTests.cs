using Domain.Entities.Lookups;

namespace Tests.Domain.Entities.Lookups
{
    public class MunicipalityTests
    {
        [Fact]
        public void Update_ModifiesPropertiesAndUpdatedBy()
        {
            var municipality = new Municipality(Guid.NewGuid(), Guid.NewGuid(), "KTM Metro", Guid.NewGuid());
            var newDistrictId = Guid.NewGuid();
            var updaterId = Guid.NewGuid();

            municipality.Update(newDistrictId, "Lalitpur Metro", updaterId);

            municipality.DistrictId.Should().Be(newDistrictId);
            municipality.Name.Should().Be("Lalitpur Metro");
            municipality.UpdatedBy.Should().Be(updaterId);
        }
    }
}