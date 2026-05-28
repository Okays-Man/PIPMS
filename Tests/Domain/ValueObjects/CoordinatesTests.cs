using Domain.Exceptions;
using Domain.ValueObjects;

namespace Tests.Domain.ValueObjects
{
    public class CoordinatesTests
    {
        [Theory]
        [InlineData(-91, 0, "Latitude must be between -90 and 90.")]
        [InlineData(91, 0, "Latitude must be between -90 and 90.")]
        [InlineData(0, -181, "Longitude must be between -180 and 180.")]
        [InlineData(0, 181, "Longitude must be between -180 and 180.")]
        public void Constructor_InvalidData_ThrowsDomainException(double lat, double lng, string expectedError)
        {
            Action act = () => new Coordinates(lat, lng);
            act.Should().Throw<DomainException>().WithMessage(expectedError);
        }

        [Fact]
        public void Constructor_ValidData_CreatesCoordinates()
        {
            var coords = new Coordinates(27.7172, 85.3240);
            coords.Latitude.Should().Be(27.7172);
            coords.Longitude.Should().Be(85.3240);
        }

        [Fact]
        public void Equals_SameValues_ReturnsTrue()
        {
            var coords1 = new Coordinates(27.7172, 85.3240);
            var coords2 = new Coordinates(27.7172, 85.3240);
            coords1.Should().Be(coords2);
        }
    }
}