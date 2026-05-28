using Domain.Exceptions;
using Domain.ValueObjects;

namespace Tests.Domain.ValueObjects
{
    public class AddressTests
    {
        [Theory]
        [InlineData("00000000-0000-0000-0000-000000000000", "Bagmati", "ValidDistrictId", "Kathmandu", "ValidMunId", "KTM", "Valid Province is required.")]
        [InlineData("ValidProvId", "", "ValidDistrictId", "Kathmandu", "ValidMunId", "KTM", "Valid Province is required.")]
        [InlineData("ValidProvId", "Bagmati", "00000000-0000-0000-0000-000000000000", "Kathmandu", "ValidMunId", "KTM", "Valid District is required.")]
        [InlineData("ValidProvId", "Bagmati", "ValidDistrictId", "", "ValidMunId", "KTM", "Valid District is required.")]
        [InlineData("ValidProvId", "Bagmati", "ValidDistrictId", "Kathmandu", "00000000-0000-0000-0000-000000000000", "KTM", "Valid Municipality is required.")]
        [InlineData("ValidProvId", "Bagmati", "ValidDistrictId", "Kathmandu", "ValidMunId", "   ", "Valid Municipality is required.")]
        public void Constructor_InvalidData_ThrowsDomainException(string provIdStr, string provName, string distIdStr, string distName, string munIdStr, string munName, string expectedError)
        {
            var provId = provIdStr == "ValidProvId" ? Guid.NewGuid() : Guid.Empty;
            var distId = distIdStr == "ValidDistrictId" ? Guid.NewGuid() : Guid.Empty;
            var munId = munIdStr == "ValidMunId" ? Guid.NewGuid() : Guid.Empty;

            Action act = () => new Address(provId, provName, distId, distName, munId, munName);

            act.Should().Throw<DomainException>().WithMessage(expectedError);
        }

        [Fact]
        public void Constructor_ValidData_CreatesAddress()
        {
            var provId = Guid.NewGuid();
            var distId = Guid.NewGuid();
            var munId = Guid.NewGuid();

            var address = new Address(provId, " Bagmati ", distId, " Kathmandu ", munId, " KTM Metro ");

            address.ProvinceId.Should().Be(provId);
            address.ProvinceName.Should().Be("Bagmati");
            address.DistrictId.Should().Be(distId);
            address.DistrictName.Should().Be("Kathmandu");
            address.MunicipalityId.Should().Be(munId);
            address.MunicipalityName.Should().Be("KTM Metro");
        }

        [Fact]
        public void Equals_SameValues_ReturnsTrue()
        {
            var provId = Guid.NewGuid();
            var distId = Guid.NewGuid();
            var munId = Guid.NewGuid();

            var address1 = new Address(provId, "Bagmati", distId, "Kathmandu", munId, "KTM Metro");
            var address2 = new Address(provId, "Bagmati", distId, "Kathmandu", munId, "KTM Metro");

            address1.Should().Be(address2);
        }
    }
}