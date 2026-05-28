using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Commands.CreateMunicipality;
using Domain.Entities.Lookups;
using Domain.Exceptions;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Commands
{
    public class CreateMunicipalityCommandHandlerTests
    {
        private readonly Mock<IMunicipalityRepository> _munRepoMock = new();
        private readonly Mock<IDistrictRepository> _distRepoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly CreateMunicipalityCommandHandler _handler;

        public CreateMunicipalityCommandHandlerTests()
        {
            _handler = new CreateMunicipalityCommandHandler(_munRepoMock.Object, _distRepoMock.Object, _uowMock.Object);
        }

        [Fact]
        public async Task Handle_DistrictNotFound_ThrowsDomainException()
        {
            var command = new CreateMunicipalityCommand(Guid.NewGuid(), "KTM Metro", Guid.NewGuid());
            _distRepoMock.Setup(r => r.GetByIdAsync(command.DistrictId, It.IsAny<CancellationToken>())).ReturnsAsync((District?)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
            await act.Should().ThrowAsync<DomainException>().WithMessage("Invalid District.");
        }

        [Fact]
        public async Task Handle_ValidCommand_AddsAndSaves()
        {
            var district = new District(Guid.NewGuid(), Guid.NewGuid(), "Kathmandu", Guid.NewGuid());
            var command = new CreateMunicipalityCommand(district.Id, "KTM Metro", Guid.NewGuid());
            _distRepoMock.Setup(r => r.GetByIdAsync(command.DistrictId, It.IsAny<CancellationToken>())).ReturnsAsync(district);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().NotBeEmpty();
            _munRepoMock.Verify(r => r.AddAsync(It.Is<Municipality>(m => m.Name == "KTM Metro"), It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}