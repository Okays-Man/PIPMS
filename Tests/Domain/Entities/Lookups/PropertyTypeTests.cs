using Domain.Entities.Lookups;

namespace Tests.Domain.Entities.Lookups
{
    public class PropertyTypeTests
    {
        [Fact]
        public void Update_ModifiesNameAndUpdatedBy()
        {
            var type = new PropertyType(Guid.NewGuid(), "Residential", Guid.NewGuid());
            var updaterId = Guid.NewGuid();

            type.Update("Commercial", updaterId);

            type.Name.Should().Be("Commercial");
            type.UpdatedBy.Should().Be(updaterId);
        }
    }
}