using Domain.Entities.Lookups;

namespace Tests.Domain.Entities.Lookups
{
    public class ProvinceTests
    {
        [Fact]
        public void Update_ModifiesNameAndUpdatedBy()
        {
            var type = new Province(Guid.NewGuid(), "Bagmati", Guid.NewGuid());
            var updaterId = Guid.NewGuid();

            type.Update("Gandaki", updaterId);

            type.Name.Should().Be("Gandaki");
            type.UpdatedBy.Should().Be(updaterId);
        }
    }
}