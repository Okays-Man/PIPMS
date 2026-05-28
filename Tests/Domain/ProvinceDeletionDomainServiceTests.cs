using System;
using System.Threading;
using System.Threading.Tasks;
using Domain.Exceptions;
using Domain.Repositories;
using Domain.Services;
using Domain.Entities.Lookups;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Domain
{
    public class DistrictDeletionDomainServiceTests
    {
        private readonly Mock<IMunicipalityRepository> _municipalityRepoMock = new();
        private readonly DistrictDeletionDomainService _service;

        public DistrictDeletionDomainServiceTests()
        {
            _service = new DistrictDeletionDomainService(_municipalityRepoMock.Object);
        }

        [Fact]
        public async Task ValidateDeletionAsync_WithExistingMunicipalities_ThrowsDomainException()
        {
            var districtId = Guid.NewGuid();
            _municipalityRepoMock.Setup(r => r.GetAllAsync(districtId, null, It.IsAny<CancellationToken>()))
                             .ReturnsAsync(new[] { new Municipality(Guid.NewGuid(), districtId, "Test Mun", Guid.NewGuid()) });

            Func<Task> act = async () => await _service.ValidateDeletionAsync(districtId);

            await act.Should().ThrowAsync<DomainException>()
                     .WithMessage("Cannot delete District because it is currently referenced by one or more Municipalities.");
        }
    }
}