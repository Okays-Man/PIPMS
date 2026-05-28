using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Commands.UpdateRiskType;
using Domain.Entities.Lookups;
using Domain.Exceptions;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Commands
{
    public class UpdateRiskTypeCommandHandlerTests
    {
        private readonly Mock<IRiskTypeRepository> _repoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly UpdateRiskTypeCommandHandler _handler;

        public UpdateRiskTypeCommandHandlerTests() => _handler = new UpdateRiskTypeCommandHandler(_repoMock.Object, _uowMock.Object);

        [Fact]
        public async Task Handle_NotFound_ThrowsException()
        {
            var command = new UpdateRiskTypeCommand(Guid.NewGuid(), "New", Guid.NewGuid());
            _repoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync((RiskType?)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
            await act.Should().ThrowAsync<DomainException>();
        }

        [Fact]
        public async Task Handle_ValidCommand_UpdatesAndSaves()
        {
            var entity = new RiskType(Guid.NewGuid(), "Old", Guid.NewGuid());
            var command = new UpdateRiskTypeCommand(entity.Id, "New", Guid.NewGuid());
            
            _repoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync(entity);

            await _handler.Handle(command, CancellationToken.None);

            entity.Name.Should().Be("New");
            _repoMock.Verify(r => r.UpdateAsync(entity, It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}