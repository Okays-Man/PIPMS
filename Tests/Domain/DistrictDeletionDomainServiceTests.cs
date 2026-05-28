using Domain.Exceptions;
using Domain.Repositories;
using Domain.Services;
using Domain.Entities.Lookups;

namespace Tests.Domain
{
    public class ProvinceDeletionDomainServiceTests
    {
        private readonly Mock<IDistrictRepository> _districtRepoMock = new();
        private readonly ProvinceDeletionDomainService _service;

        public ProvinceDeletionDomainServiceTests()
        {
            _service = new ProvinceDeletionDomainService(_districtRepoMock.Object);
        }

        [Fact]
        public async Task ValidateDeletionAsync_WithExistingDistricts_ThrowsDomainException()
        {
            var provinceId = Guid.NewGuid();
            _districtRepoMock.Setup(r => r.GetAllAsync(provinceId, null, It.IsAny<CancellationToken>()))
                             .ReturnsAsync(new[] { new District(Guid.NewGuid(), provinceId, "Test Dist", Guid.NewGuid()) });

            Func<Task> act = async () => await _service.ValidateDeletionAsync(provinceId);

            await act.Should().ThrowAsync<DomainException>()
                     .WithMessage("Cannot delete Province because it is currently referenced by one or more Districts.");
        }
    }
}