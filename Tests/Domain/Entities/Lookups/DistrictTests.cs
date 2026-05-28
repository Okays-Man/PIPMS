using Domain.Entities.Lookups;

namespace Tests.Domain.Entities.Lookups
{
    public class DistrictTests
    {
        [Fact]
        public void Update_ModifiesPropertiesAndUpdatedBy()
        {
            var district = new District(Guid.NewGuid(), Guid.NewGuid(), "Kathmandu", Guid.NewGuid());
            var newProvinceId = Guid.NewGuid();
            var updaterId = Guid.NewGuid();

            district.Update(newProvinceId, "Lalitpur", updaterId);

            district.ProvinceId.Should().Be(newProvinceId);
            district.Name.Should().Be("Lalitpur");
            district.UpdatedBy.Should().Be(updaterId);
        }
    }
}