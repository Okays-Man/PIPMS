using Application.Common.Caching;
using Application.Features.Policies.Commands.DeletePolicy;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Tests.Application.Policies.Commands
{
    public class DeletePolicyCommandHandlerTests
    {
        private readonly Mock<IPolicyRepository> _policyRepoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly Mock<ILogger<DeletePolicyCommandHandler>> _loggerMock = new();
        private readonly Mock<ICacheService> _cacheServiceMock = new();
        private readonly DeletePolicyCommandHandler _handler;

        public DeletePolicyCommandHandlerTests()
        {
            _handler = new DeletePolicyCommandHandler(_policyRepoMock.Object, _uowMock.Object, _loggerMock.Object, _cacheServiceMock.Object);
        }

        [Fact]
        public async Task Handle_WhenPolicyNotFound_ThrowsDomainException()
        {
            var policyId = Guid.NewGuid();
            var command = new DeletePolicyCommand(policyId);

            _policyRepoMock.Setup(r => r.GetByIdAsync(policyId, It.IsAny<CancellationToken>())).ReturnsAsync((Policy?)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
            await act.Should().ThrowAsync<DomainException>().WithMessage($"Policy with ID {policyId} was not found.");
        }

        [Fact]
        public async Task Handle_WithValidId_DeletesPolicyAndClearsCache()
        {
            var existingPolicy = Policy.Create("POL-1", new InsuredPerson("T", new PhoneNumber("9800000000"), new EmailAddress("t@t.com"), "1"), new PropertyDetails(Guid.NewGuid(), "PT", Guid.NewGuid(), "CT", 2000, 1, 2026), new Address(Guid.NewGuid(), "P", Guid.NewGuid(), "D", Guid.NewGuid(), "M"), new Coordinates(0, 0), new Money(100), new Money(10), new RiskSnapshot(Guid.NewGuid(), "R"), new PolicyPeriod(new DateOnly(2000, 1, 1), new DateOnly(2001, 1, 1)), Guid.NewGuid(), DateTime.UtcNow);

            _policyRepoMock.Setup(r => r.GetByIdAsync(existingPolicy.Id, It.IsAny<CancellationToken>())).ReturnsAsync(existingPolicy);

            var command = new DeletePolicyCommand(existingPolicy.Id);

            await _handler.Handle(command, CancellationToken.None);

            _policyRepoMock.Verify(r => r.DeleteAsync(existingPolicy, It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            _cacheServiceMock.Verify(c => c.RemoveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
        }
    }
}