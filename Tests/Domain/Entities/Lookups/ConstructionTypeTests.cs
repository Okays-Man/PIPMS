using Domain.Entities.Lookups;

namespace Tests.Domain.Entities.Lookups
{
    public class ConstructionTypeTests
    {
        [Fact]
        public void Update_ModifiesNameAndUpdatedBy()
        {
            var type = new ConstructionType(Guid.NewGuid(), "RCC", Guid.NewGuid());
            var updaterId = Guid.NewGuid();

            type.Update("Steel Frame", updaterId);

            type.Name.Should().Be("Steel Frame");
            type.UpdatedBy.Should().Be(updaterId);
        }
    }
}