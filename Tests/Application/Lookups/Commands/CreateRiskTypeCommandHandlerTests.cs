using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Commands.CreateRiskType;
using Domain.Entities.Lookups;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Commands
{
    public class CreateRiskTypeCommandHandlerTests
    {
        private readonly Mock<IRiskTypeRepository> _repoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly CreateRiskTypeCommandHandler _handler;

        public CreateRiskTypeCommandHandlerTests() => _handler = new CreateRiskTypeCommandHandler(_repoMock.Object, _uowMock.Object);

        [Fact]
        public async Task Handle_ValidCommand_AddsAndSaves()
        {
            var command = new CreateRiskTypeCommand("High", Guid.NewGuid());
            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().NotBeEmpty();
            _repoMock.Verify(r => r.AddAsync(It.Is<RiskType>(c => c.Name == "High"), It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}