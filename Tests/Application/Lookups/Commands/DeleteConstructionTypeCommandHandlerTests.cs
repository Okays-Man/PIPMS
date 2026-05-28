using Application.Features.Lookups.Commands.DeleteConstructionType;
using Domain.Entities.Lookups;
using Domain.Exceptions;
using Domain.Repositories;

namespace Tests.Application.Lookups.Commands
{
    public class DeleteConstructionTypeCommandHandlerTests
    {
        private readonly Mock<IConstructionTypeRepository> _repoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly DeleteConstructionTypeCommandHandler _handler;

        public DeleteConstructionTypeCommandHandlerTests()
        {
            _handler = new DeleteConstructionTypeCommandHandler(_repoMock.Object, _uowMock.Object);
        }

        [Fact]
        public async Task Handle_NotFound_ThrowsDomainException()
        {
            var command = new DeleteConstructionTypeCommand(Guid.NewGuid());
            _repoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync((ConstructionType?)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
            await act.Should().ThrowAsync<DomainException>().WithMessage($"ConstructionType with ID {command.Id} not found.");
        }

        [Fact]
        public async Task Handle_ValidCommand_DeletesAndSaves()
        {
            var existing = new ConstructionType(Guid.NewGuid(), "RCC", Guid.NewGuid());
            var command = new DeleteConstructionTypeCommand(existing.Id);
            _repoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync(existing);

            await _handler.Handle(command, CancellationToken.None);

            _repoMock.Verify(r => r.DeleteAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}

