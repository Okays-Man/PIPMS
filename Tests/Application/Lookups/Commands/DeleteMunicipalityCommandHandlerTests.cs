using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Commands.DeleteMunicipality;
using Domain.Entities.Lookups;
using Domain.Exceptions;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Commands
{
    public class DeleteMunicipalityCommandHandlerTests
    {
        private readonly Mock<IMunicipalityRepository> _repoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly DeleteMunicipalityCommandHandler _handler;

        public DeleteMunicipalityCommandHandlerTests() => _handler = new DeleteMunicipalityCommandHandler(_repoMock.Object, _uowMock.Object);

        [Fact]
        public async Task Handle_NotFound_ThrowsException()
        {
            var command = new DeleteMunicipalityCommand(Guid.NewGuid());
            _repoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync((Municipality?)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
            await act.Should().ThrowAsync<DomainException>();
        }

        [Fact]
        public async Task Handle_ValidCommand_DeletesAndSaves()
        {
            var entity = new Municipality(Guid.NewGuid(), Guid.NewGuid(), "Metro", Guid.NewGuid());
            var command = new DeleteMunicipalityCommand(entity.Id);
            _repoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync(entity);

            await _handler.Handle(command, CancellationToken.None);

            _repoMock.Verify(r => r.DeleteAsync(entity, It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}