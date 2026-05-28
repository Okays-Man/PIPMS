using Domain.Exceptions;
using Domain.ValueObjects;

namespace Tests.Domain.ValueObjects
{
    public class PropertyDetailsTests
    {
        [Fact]
        public void Constructor_InvalidPropertyType_ThrowsDomainException()
        {
            Action act = () => new PropertyDetails(Guid.Empty, "Residential", Guid.NewGuid(), "RCC", 2020, 2, 2026);
            act.Should().Throw<DomainException>().WithMessage("Valid Property Type is required.");
        }

        [Fact]
        public void Constructor_InvalidConstructionType_ThrowsDomainException()
        {
            Action act = () => new PropertyDetails(Guid.NewGuid(), "Residential", Guid.Empty, "RCC", 2020, 2, 2026);
            act.Should().Throw<DomainException>().WithMessage("Valid Construction Type is required.");
        }

        [Fact]
        public void Constructor_YearBuiltTooOld_ThrowsDomainException()
        {
            Action act = () => new PropertyDetails(Guid.NewGuid(), "Residential", Guid.NewGuid(), "RCC", 1799, 2, 2026);
            act.Should().Throw<DomainException>().WithMessage("Invalid year built.");
        }

        [Fact]
        public void Constructor_YearBuiltInFuture_ThrowsDomainException()
        {
            Action act = () => new PropertyDetails(Guid.NewGuid(), "Residential", Guid.NewGuid(), "RCC", 2028, 2, 2026);
            act.Should().Throw<DomainException>().WithMessage("Invalid year built.");
        }

        [Fact]
        public void Constructor_InvalidNumberOfFloors_ThrowsDomainException()
        {
            Action act = () => new PropertyDetails(Guid.NewGuid(), "Residential", Guid.NewGuid(), "RCC", 2020, 0, 2026);
            act.Should().Throw<DomainException>().WithMessage("Number of floors must be at least 1.");
        }

        [Fact]
        public void Constructor_ValidData_CreatesPropertyDetails()
        {
            var pId = Guid.NewGuid();
            var cId = Guid.NewGuid();
            var details = new PropertyDetails(pId, "Residential", cId, "RCC", 2020, 2, 2026);

            details.PropertyTypeId.Should().Be(pId);
            details.PropertyTypeName.Should().Be("Residential");
            details.ConstructionTypeId.Should().Be(cId);
            details.ConstructionTypeName.Should().Be("RCC");
            details.YearBuilt.Should().Be(2020);
            details.NumberOfFloors.Should().Be(2);
        }

        [Fact]
        public void Equals_SameValues_ReturnsTrue()
        {
            var pId = Guid.NewGuid();
            var cId = Guid.NewGuid();
            var d1 = new PropertyDetails(pId, "Res", cId, "RCC", 2020, 2, 2026);
            var d2 = new PropertyDetails(pId, "Res", cId, "RCC", 2020, 2, 2026);
            d1.Should().Be(d2);
        }
    }
}