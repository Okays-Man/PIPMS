using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Commands.DeletePropertyType;
using Domain.Entities.Lookups;
using Domain.Exceptions;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Commands
{
    public class DeletePropertyTypeCommandHandlerTests
    {
        private readonly Mock<IPropertyTypeRepository> _repoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly DeletePropertyTypeCommandHandler _handler;

        public DeletePropertyTypeCommandHandlerTests() => _handler = new DeletePropertyTypeCommandHandler(_repoMock.Object, _uowMock.Object);

        [Fact]
        public async Task Handle_NotFound_ThrowsException()
        {
            var command = new DeletePropertyTypeCommand(Guid.NewGuid());
            _repoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync((PropertyType?)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
            await act.Should().ThrowAsync<DomainException>();
        }

        [Fact]
        public async Task Handle_ValidCommand_DeletesAndSaves()
        {
            var entity = new PropertyType(Guid.NewGuid(), "Commercial", Guid.NewGuid());
            var command = new DeletePropertyTypeCommand(entity.Id);
            _repoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync(entity);

            await _handler.Handle(command, CancellationToken.None);

            _repoMock.Verify(r => r.DeleteAsync(entity, It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}