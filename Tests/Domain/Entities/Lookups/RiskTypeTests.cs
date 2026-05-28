using Domain.Entities.Lookups;

namespace Tests.Domain.Entities.Lookups
{
    public class RiskTypeTests
    {
        [Fact]
        public void Update_ModifiesNameAndUpdatedBy()
        {
            var type = new RiskType(Guid.NewGuid(), "Low", Guid.NewGuid());
            var updaterId = Guid.NewGuid();

            type.Update("High", updaterId);

            type.Name.Should().Be("High");
            type.UpdatedBy.Should().Be(updaterId);
        }
    }
}