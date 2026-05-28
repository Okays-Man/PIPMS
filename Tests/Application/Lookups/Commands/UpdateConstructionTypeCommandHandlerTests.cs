using Application.Features.Lookups.Commands.UpdateConstructionType;
using Domain.Entities.Lookups;
using Domain.Exceptions;
using Domain.Repositories;

namespace Tests.Application.Lookups.Commands
{
    public class UpdateConstructionTypeCommandHandlerTests
    {
        private readonly Mock<IConstructionTypeRepository> _repoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly UpdateConstructionTypeCommandHandler _handler;

        public UpdateConstructionTypeCommandHandlerTests()
        {
            _handler = new UpdateConstructionTypeCommandHandler(_repoMock.Object, _uowMock.Object);
        }

        [Fact]
        public async Task Handle_NotFound_ThrowsDomainException()
        {
            var command = new UpdateConstructionTypeCommand(Guid.NewGuid(), "Steel", Guid.NewGuid());
            _repoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync((ConstructionType?)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
            await act.Should().ThrowAsync<DomainException>().WithMessage($"ConstructionType with ID {command.Id} not found.");
        }

        [Fact]
        public async Task Handle_ValidCommand_UpdatesAndSaves()
        {
            var existing = new ConstructionType(Guid.NewGuid(), "RCC", Guid.NewGuid());
            var command = new UpdateConstructionTypeCommand(existing.Id, "Steel", Guid.NewGuid());
            _repoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync(existing);

            await _handler.Handle(command, CancellationToken.None);

            existing.Name.Should().Be("Steel");
            _repoMock.Verify(r => r.UpdateAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}