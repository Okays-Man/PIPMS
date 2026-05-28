using Application.Features.Policies.Commands.CreatePolicy;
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
    public class CreatePolicyCommandHandlerTests
    {
        private readonly Mock<IPolicyRepository> _policyRepoMock = new();
        private readonly Mock<IPolicyDependencyValidator> _validatorMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly Mock<TimeProvider> _timeProviderMock = new();
        private readonly CreatePolicyCommandHandler _handler;

        public CreatePolicyCommandHandlerTests()
        {
            _timeProviderMock.Setup(t => t.GetUtcNow()).Returns(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

            _handler = new CreatePolicyCommandHandler(
                _policyRepoMock.Object, _validatorMock.Object, _uowMock.Object, _timeProviderMock.Object);
        }

        [Fact]
        public async Task Handle_WhenPolicyNumberExists_ThrowsDomainException()
        {
            var command = new CreatePolicyCommand("EXISTING", "Test", "9800", "t@t.com", "123", Guid.NewGuid(), Guid.NewGuid(), 2020, 1, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 27.0, 85.0, 1000m, 100m, Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1), Guid.NewGuid());

            _policyRepoMock.Setup(r => r.GetByPolicyNumberAsync("EXISTING", It.IsAny<CancellationToken>()))
                           .ReturnsAsync(Policy.Create("EXISTING", new InsuredPerson("T", new PhoneNumber("9800000000"), new EmailAddress("t@t.com"), "1"), new PropertyDetails(Guid.NewGuid(), "PT", Guid.NewGuid(), "CT", 2000, 1, 2026), new Address(Guid.NewGuid(), "P", Guid.NewGuid(), "D", Guid.NewGuid(), "M"), new Coordinates(0, 0), new Money(100), new Money(10), new RiskSnapshot(Guid.NewGuid(), "R"), new PolicyPeriod(new DateOnly(2000, 1, 1), new DateOnly(2001, 1, 1)), Guid.NewGuid(), DateTime.UtcNow));

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
            await act.Should().ThrowAsync<DomainException>().WithMessage("Policy with number EXISTING already exists.");
        }

        [Fact]
        public async Task Handle_WithMissingLookups_ThrowsDomainException()
        {
            var command = new CreatePolicyCommand("NEW", "Test", "9800000000", "t@t.com", "123", Guid.NewGuid(), Guid.NewGuid(), 2020, 1, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 27.0, 85.0, 1000m, 100m, Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1), Guid.NewGuid());

            _policyRepoMock.Setup(r => r.GetByPolicyNumberAsync("NEW", It.IsAny<CancellationToken>())).ReturnsAsync((Policy?)null);
            _validatorMock.Setup(v => v.ValidateAndGetDependenciesAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                          .ThrowsAsync(new DomainException("Invalid Province."));

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
            await act.Should().ThrowAsync<DomainException>().WithMessage("Invalid Province.");
        }

        [Fact]
        public async Task Handle_WithValidDependencies_CreatesPolicyAndSaves()
        {
            _policyRepoMock.Setup(r => r.GetByPolicyNumberAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((Policy?)null);
            _validatorMock.Setup(v => v.ValidateAndGetDependenciesAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new PolicyDependencies("Prov", "Dist", "Mun", "Prop", "Const", "Risk"));

            var command = new CreatePolicyCommand("NEW-POL", "Test", "9800000000", "t@t.com", "123", Guid.NewGuid(), Guid.NewGuid(), 2020, 1, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 27.0, 85.0, 1000m, 100m, Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1), Guid.NewGuid());

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().NotBeEmpty();
            _policyRepoMock.Verify(r => r.AddAsync(It.Is<Policy>(p => p.PolicyNumber == "NEW-POL"), It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}