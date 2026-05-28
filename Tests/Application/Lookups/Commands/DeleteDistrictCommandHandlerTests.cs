using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Commands.DeleteDistrict;
using Domain.Entities.Lookups;
using Domain.Exceptions;
using Domain.Repositories;
using Domain.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Commands
{
    public class DeleteDistrictCommandHandlerTests
    {
        private readonly Mock<IDistrictRepository> _districtRepoMock = new();
        private readonly Mock<IMunicipalityRepository> _municipalityRepoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly DeleteDistrictCommandHandler _handler;

        public DeleteDistrictCommandHandlerTests()
        {
            var domainService = new DistrictDeletionDomainService(_municipalityRepoMock.Object);
            _handler = new DeleteDistrictCommandHandler(_districtRepoMock.Object, domainService, _uowMock.Object);
        }

        [Fact]
        public async Task Handle_DistrictNotFound_ThrowsDomainException()
        {
            var command = new DeleteDistrictCommand(Guid.NewGuid());
            _districtRepoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync((District?)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<DomainException>().WithMessage($"District with ID {command.Id} not found.");
        }

        [Fact]
        public async Task Handle_WhenDomainServiceThrows_PassesExceptionUp()
        {
            var existingDistrict = new District(Guid.NewGuid(), Guid.NewGuid(), "Jhapa", Guid.NewGuid());
            var command = new DeleteDistrictCommand(existingDistrict.Id);

            _districtRepoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingDistrict);

            _municipalityRepoMock.Setup(r => r.GetAllAsync(existingDistrict.Id, null, It.IsAny<CancellationToken>())).ReturnsAsync(new[] { new Municipality(Guid.NewGuid(), existingDistrict.Id, "Mun", Guid.NewGuid()) });

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
            await act.Should().ThrowAsync<DomainException>().WithMessage("Cannot delete District because it is currently referenced by one or more Municipalities.");
        }

        [Fact]
        public async Task Handle_ValidCommand_DeletesAndSaves()
        {
            var existingDistrict = new District(Guid.NewGuid(), Guid.NewGuid(), "Jhapa", Guid.NewGuid());
            var command = new DeleteDistrictCommand(existingDistrict.Id);

            _districtRepoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingDistrict);

            _municipalityRepoMock.Setup(r => r.GetAllAsync(existingDistrict.Id, null, It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<Municipality>());

            await _handler.Handle(command, CancellationToken.None);

            _districtRepoMock.Verify(r => r.DeleteAsync(existingDistrict, It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}