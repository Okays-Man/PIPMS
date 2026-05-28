using Domain.Exceptions;
using Domain.ValueObjects;

namespace Tests.Domain.ValueObjects
{
    public class RiskSnapshotTests
    {
        [Fact]
        public void Constructor_EmptyRiskId_ThrowsDomainException()
        {
            Action act = () => new RiskSnapshot(Guid.Empty, "Low");
            act.Should().Throw<DomainException>().WithMessage("RiskTypeId is required.");
        }

        [Fact]
        public void Constructor_EmptyRiskName_ThrowsDomainException()
        {
            Action act = () => new RiskSnapshot(Guid.NewGuid(), "   ");
            act.Should().Throw<DomainException>().WithMessage("RiskTypeName is required.");
        }

        [Fact]
        public void Constructor_ValidData_CreatesRiskSnapshot()
        {
            var rId = Guid.NewGuid();
            var risk = new RiskSnapshot(rId, "High");
            risk.RiskTypeId.Should().Be(rId);
            risk.RiskTypeName.Should().Be("High");
        }

        [Fact]
        public void Equals_SameValues_ReturnsTrue()
        {
            var rId = Guid.NewGuid();
            var r1 = new RiskSnapshot(rId, "Low");
            var r2 = new RiskSnapshot(rId, "Low");
            r1.Should().Be(r2);
        }
    }
}