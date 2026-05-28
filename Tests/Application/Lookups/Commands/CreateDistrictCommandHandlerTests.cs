using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Commands.CreateDistrict;
using Domain.Entities.Lookups;
using Domain.Exceptions;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Commands
{
    public class CreateDistrictCommandHandlerTests
    {
        private readonly Mock<IDistrictRepository> _districtRepoMock = new();
        private readonly Mock<IProvinceRepository> _provinceRepoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly CreateDistrictCommandHandler _handler;

        public CreateDistrictCommandHandlerTests()
        {
            _handler = new CreateDistrictCommandHandler(
                _districtRepoMock.Object,
                _provinceRepoMock.Object,
                _uowMock.Object);
        }

        [Fact]
        public async Task Handle_ProvinceNotFound_ThrowsDomainException()
        {
            var command = new CreateDistrictCommand(Guid.NewGuid(), "Jhapa", Guid.NewGuid());
            _provinceRepoMock.Setup(r => r.GetByIdAsync(command.ProvinceId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Province?)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<DomainException>().WithMessage("Invalid Province.");
            _districtRepoMock.Verify(r => r.AddAsync(It.IsAny<District>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ValidCommand_AddsAndSaves()
        {
            var province = new Province(Guid.NewGuid(), "Koshi", Guid.NewGuid());
            var command = new CreateDistrictCommand(province.Id, "Jhapa", Guid.NewGuid());

            _provinceRepoMock.Setup(r => r.GetByIdAsync(command.ProvinceId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(province);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().NotBeEmpty();
            _districtRepoMock.Verify(r => r.AddAsync(It.Is<District>(d => d.Name == "Jhapa" && d.ProvinceId == province.Id), It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}