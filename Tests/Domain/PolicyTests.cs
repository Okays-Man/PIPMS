using Domain.Entities;
using Domain.Events;
using Domain.Exceptions;
using Domain.ValueObjects;
using FluentAssertions;
using System;
using System.Linq;
using Xunit;

namespace Tests.Domain
{
    public class PolicyTests
    {
        private readonly InsuredPerson _validPerson = new("John", new PhoneNumber("9800000000"), new EmailAddress("test@test.com"), "123");
        private readonly PropertyDetails _validProperty = new(Guid.NewGuid(), "Residential", Guid.NewGuid(), "RCC", 2020, 2, 2026);
        private readonly Address _validAddress = new(Guid.NewGuid(), "Prov", Guid.NewGuid(), "Dist", Guid.NewGuid(), "Mun");
        private readonly Coordinates _validLocation = new(27.0, 85.0);
        private readonly Money _validSumInsured = new(10000m);
        private readonly Money _validPremium = new(500m);
        private readonly RiskSnapshot _validRisk = new(Guid.NewGuid(), "Low");
        private readonly PolicyPeriod _validPeriod = new(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1));
        private readonly Guid _userId = Guid.NewGuid();
        private readonly TimeProvider _timeProvider = TimeProvider.System;

        [Fact]
        public void Create_WithValidData_ShouldReturnPolicy_And_RaiseCreatedEvent()
        {
            var policy = Policy.Create("POL-001", _validPerson, _validProperty, _validAddress, _validLocation, _validSumInsured, _validPremium, _validRisk, _validPeriod, _userId, _timeProvider.GetUtcNow().UtcDateTime);

            policy.Should().NotBeNull();
            policy.PolicyNumber.Should().Be("POL-001");

            policy.DomainEvents.Should().ContainSingle();
            var domainEvent = policy.DomainEvents.First() as PolicyCreatedEvent;
            domainEvent.Should().NotBeNull();
            domainEvent!.PolicyNumber.Should().Be("POL-001");
        }

        [Fact]
        public void Create_WithPremiumHigherThanSumInsured_ShouldThrowDomainException()
        {
            var invalidPremium = new Money(15000m); 

            Action act = () => Policy.Create("POL-001", _validPerson, _validProperty, _validAddress, _validLocation, _validSumInsured, invalidPremium, _validRisk, _validPeriod, _userId, _timeProvider.GetUtcNow().UtcDateTime);

            act.Should().Throw<DomainException>().WithMessage("Premium amount must be less than the total sum insured.");
        }

        [Fact]
        public void Renew_WithOverlappingPeriod_ShouldThrowDomainException()
        {
            var policy = Policy.Create("POL-001", _validPerson, _validProperty, _validAddress, _validLocation, _validSumInsured, _validPremium, _validRisk, _validPeriod, _userId, _timeProvider.GetUtcNow().UtcDateTime);
            policy.ClearDomainEvents();

            var overlappingPeriod = new PolicyPeriod(new DateOnly(2026, 6, 1), new DateOnly(2027, 6, 1));

            Action act = () => policy.Renew(overlappingPeriod, _validPremium, _userId, _timeProvider.GetUtcNow().UtcDateTime);

            act.Should().Throw<DomainException>().WithMessage("New policy period cannot overlap with the active current period.");
        }
    }
}