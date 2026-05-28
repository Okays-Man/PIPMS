using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Commands.UpdateMunicipality;
using Domain.Entities.Lookups;
using Domain.Exceptions;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Commands
{
    public class UpdateMunicipalityCommandHandlerTests
    {
        private readonly Mock<IMunicipalityRepository> _munRepoMock = new();
        private readonly Mock<IDistrictRepository> _distRepoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly UpdateMunicipalityCommandHandler _handler;

        public UpdateMunicipalityCommandHandlerTests() => _handler = new UpdateMunicipalityCommandHandler(_munRepoMock.Object, _distRepoMock.Object, _uowMock.Object);

        [Fact]
        public async Task Handle_NotFound_ThrowsException()
        {
            var command = new UpdateMunicipalityCommand(Guid.NewGuid(), Guid.NewGuid(), "New", Guid.NewGuid());
            _munRepoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync((Municipality?)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
            await act.Should().ThrowAsync<DomainException>();
        }

        [Fact]
        public async Task Handle_ValidCommand_UpdatesAndSaves()
        {
            var district = new District(Guid.NewGuid(), Guid.NewGuid(), "Dist", Guid.NewGuid());
            var entity = new Municipality(Guid.NewGuid(), Guid.NewGuid(), "Old", Guid.NewGuid());
            var command = new UpdateMunicipalityCommand(entity.Id, district.Id, "New", Guid.NewGuid());
            
            _munRepoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
            _distRepoMock.Setup(r => r.GetByIdAsync(command.DistrictId, It.IsAny<CancellationToken>())).ReturnsAsync(district);

            await _handler.Handle(command, CancellationToken.None);

            entity.Name.Should().Be("New");
            _munRepoMock.Verify(r => r.UpdateAsync(entity, It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}