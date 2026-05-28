using Application.Features.Lookups.Commands.CreateConstructionType;
using Domain.Entities.Lookups;
using Domain.Repositories;

namespace Tests.Application.Lookups.Commands
{
    public class CreateConstructionTypeCommandHandlerTests
    {
        private readonly Mock<IConstructionTypeRepository> _repoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly CreateConstructionTypeCommandHandler _handler;

        public CreateConstructionTypeCommandHandlerTests()
        {
            _handler = new CreateConstructionTypeCommandHandler(_repoMock.Object, _uowMock.Object);
        }

        [Fact]
        public async Task Handle_ValidCommand_AddsAndSaves()
        {
            var command = new CreateConstructionTypeCommand("RCC", Guid.NewGuid());
            
            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().NotBeEmpty();
            _repoMock.Verify(r => r.AddAsync(It.Is<ConstructionType>(c => c.Name == "RCC"), It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}