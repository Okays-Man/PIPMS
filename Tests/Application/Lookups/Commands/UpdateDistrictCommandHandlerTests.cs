using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Commands.UpdateDistrict;
using Domain.Entities.Lookups;
using Domain.Exceptions;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Commands
{
    public class UpdateDistrictCommandHandlerTests
    {
        private readonly Mock<IDistrictRepository> _districtRepoMock = new();
        private readonly Mock<IProvinceRepository> _provinceRepoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly UpdateDistrictCommandHandler _handler;

        public UpdateDistrictCommandHandlerTests()
        {
            _handler = new UpdateDistrictCommandHandler(
                _districtRepoMock.Object,
                _provinceRepoMock.Object,
                _uowMock.Object);
        }

        [Fact]
        public async Task Handle_DistrictNotFound_ThrowsDomainException()
        {
            var command = new UpdateDistrictCommand(Guid.NewGuid(), Guid.NewGuid(), "Morang", Guid.NewGuid());
            _districtRepoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync((District?)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<DomainException>().WithMessage($"District with ID {command.Id} not found.");
        }

        [Fact]
        public async Task Handle_ProvinceNotFound_ThrowsDomainException()
        {
            var existingDistrict = new District(Guid.NewGuid(), Guid.NewGuid(), "Jhapa", Guid.NewGuid());
            var command = new UpdateDistrictCommand(existingDistrict.Id, Guid.NewGuid(), "Morang", Guid.NewGuid());

            _districtRepoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingDistrict);
            _provinceRepoMock.Setup(r => r.GetByIdAsync(command.ProvinceId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Province?)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<DomainException>().WithMessage("Invalid Province.");
        }

        [Fact]
        public async Task Handle_ValidCommand_UpdatesAndSaves()
        {
            var existingDistrict = new District(Guid.NewGuid(), Guid.NewGuid(), "Jhapa", Guid.NewGuid());
            var targetProvince = new Province(Guid.NewGuid(), "Koshi", Guid.NewGuid());
            var command = new UpdateDistrictCommand(existingDistrict.Id, targetProvince.Id, "Morang", Guid.NewGuid());

            _districtRepoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingDistrict);
            _provinceRepoMock.Setup(r => r.GetByIdAsync(command.ProvinceId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(targetProvince);

            await _handler.Handle(command, CancellationToken.None);

            existingDistrict.Name.Should().Be("Morang");
            existingDistrict.ProvinceId.Should().Be(targetProvince.Id);
            _districtRepoMock.Verify(r => r.UpdateAsync(existingDistrict, It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}