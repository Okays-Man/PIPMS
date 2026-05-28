using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Commands.CreatePropertyType;
using Domain.Entities.Lookups;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Commands
{
    public class CreatePropertyTypeCommandHandlerTests
    {
        private readonly Mock<IPropertyTypeRepository> _repoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly CreatePropertyTypeCommandHandler _handler;

        public CreatePropertyTypeCommandHandlerTests() => _handler = new CreatePropertyTypeCommandHandler(_repoMock.Object, _uowMock.Object);

        [Fact]
        public async Task Handle_ValidCommand_AddsAndSaves()
        {
            var command = new CreatePropertyTypeCommand("Residential", Guid.NewGuid());
            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().NotBeEmpty();
            _repoMock.Verify(r => r.AddAsync(It.Is<PropertyType>(c => c.Name == "Residential"), It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}