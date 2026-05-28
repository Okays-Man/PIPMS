using Application.Common.Caching;
using Application.Features.Policies.Commands.UpdatePolicy;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using Domain.Services;
using Domain.ValueObjects;
using FluentAssertions;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Tests.Application.Policies.Commands
{
    public class UpdatePolicyCommandHandlerTests
    {
        private readonly Mock<IPolicyRepository> _policyRepoMock = new();
        private readonly Mock<IPolicyDependencyValidator> _validatorMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly Mock<TimeProvider> _timeProviderMock = new();
        private readonly Mock<ICacheService> _cacheServiceMock = new();
        private readonly UpdatePolicyCommandHandler _handler;

        public UpdatePolicyCommandHandlerTests()
        {
            _timeProviderMock.Setup(t => t.GetUtcNow()).Returns(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

            _handler = new UpdatePolicyCommandHandler(
                _policyRepoMock.Object, _validatorMock.Object, _uowMock.Object, _timeProviderMock.Object, _cacheServiceMock.Object);
        }

        [Fact]
        public async Task Handle_WhenPolicyNotFound_ThrowsDomainException()
        {
            var policyId = Guid.NewGuid();
            var command = new UpdatePolicyCommand(policyId, "Test", "9800000000", "t@t.com", "123", Guid.NewGuid(), Guid.NewGuid(), 2020, 1, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 27.0, 85.0, 1000m, 100m, Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1), Guid.NewGuid());

            _policyRepoMock.Setup(r => r.GetByIdAsync(policyId, It.IsAny<CancellationToken>())).ReturnsAsync((Policy?)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
            await act.Should().ThrowAsync<DomainException>().WithMessage($"Policy with ID {policyId} not found.");
        }

        [Fact]
        public async Task Handle_WithValidDependencies_UpdatesPolicyAndClearsCache()
        {
            var policyId = Guid.NewGuid();
            var existingPolicy = Policy.Create("POL-1", new InsuredPerson("T", new PhoneNumber("9800000000"), new EmailAddress("t@t.com"), "1"), new PropertyDetails(Guid.NewGuid(), "PT", Guid.NewGuid(), "CT", 2000, 1, 2026), new Address(Guid.NewGuid(), "P", Guid.NewGuid(), "D", Guid.NewGuid(), "M"), new Coordinates(0, 0), new Money(100), new Money(10), new RiskSnapshot(Guid.NewGuid(), "R"), new PolicyPeriod(new DateOnly(2000, 1, 1), new DateOnly(2001, 1, 1)), Guid.NewGuid(), DateTime.UtcNow);

            _policyRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(existingPolicy);
            _validatorMock.Setup(v => v.ValidateAndGetDependenciesAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PolicyDependencies("Prov", "Dist", "Mun", "Prop", "Const", "Risk"));

            var command = new UpdatePolicyCommand(existingPolicy.Id, "Updated Insured", "9800000000", "t@t.com", "123", Guid.NewGuid(), Guid.NewGuid(), 2020, 1, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 27.0, 85.0, 1000m, 100m, Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1), Guid.NewGuid());

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().Be(existingPolicy.Id);
            existingPolicy.InsuredPerson.Name.Should().Be("Updated Insured");
            _policyRepoMock.Verify(r => r.UpdateAsync(existingPolicy, It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            _cacheServiceMock.Verify(c => c.RemoveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
        }
    }
}