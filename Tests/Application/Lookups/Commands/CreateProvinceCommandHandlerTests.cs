using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Commands.CreateProvince;
using Domain.Entities.Lookups;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Commands
{
    public class CreateProvinceCommandHandlerTests
    {
        private readonly Mock<IProvinceRepository> _repoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly CreateProvinceCommandHandler _handler;

        public CreateProvinceCommandHandlerTests() => _handler = new CreateProvinceCommandHandler(_repoMock.Object, _uowMock.Object);

        [Fact]
        public async Task Handle_ValidCommand_AddsAndSaves()
        {
            var command = new CreateProvinceCommand("Bagmati", Guid.NewGuid());
            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().NotBeEmpty();
            _repoMock.Verify(r => r.AddAsync(It.Is<Province>(c => c.Name == "Bagmati"), It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}