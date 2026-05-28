using Domain.Entities;
using Domain.Events;
using Domain.Exceptions;
using Domain.ValueObjects;
using FluentAssertions;
using System;
using System.Linq;
using Xunit;

namespace Tests.Domain.Entities
{
    public class PolicyTests
    {
        private readonly InsuredPerson _person = new("John", new PhoneNumber("9800000000"), new EmailAddress("test@test.com"), "123");
        private readonly PropertyDetails _property = new(Guid.NewGuid(), "Res", Guid.NewGuid(), "RCC", 2020, 2, 2026);
        private readonly Address _address = new(Guid.NewGuid(), "Prov", Guid.NewGuid(), "Dist", Guid.NewGuid(), "Mun");
        private readonly Coordinates _location = new(27.0, 85.0);
        private readonly Money _sumInsured = new(10000m);
        private readonly Money _premium = new(500m);
        private readonly RiskSnapshot _risk = new(Guid.NewGuid(), "Low");
        private readonly PolicyPeriod _period = new(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1));
        private readonly Guid _userId = Guid.NewGuid();
        private readonly TimeProvider _timeProvider = TimeProvider.System;

        [Fact]
        public void Create_EmptyPolicyNumber_ThrowsDomainException()
        {
            Action act = () => Policy.Create("", _person, _property, _address, _location, _sumInsured, _premium, _risk, _period, _userId, _timeProvider.GetUtcNow().UtcDateTime);
            act.Should().Throw<DomainException>().WithMessage("Policy number is required.");
        }

        [Fact]
        public void Create_CurrencyMismatch_ThrowsDomainException()
        {
            var usdPremium = new Money(500m, "USD");
            Action act = () => Policy.Create("POL-1", _person, _property, _address, _location, _sumInsured, usdPremium, _risk, _period, _userId, _timeProvider.GetUtcNow().UtcDateTime);
            act.Should().Throw<DomainException>().WithMessage("Sum insured currency and premium currency must match.");
        }

        [Fact]
        public void Create_ZeroSumInsured_ThrowsDomainException()
        {
            var zeroSum = new Money(0m);
            Action act = () => Policy.Create("POL-1", _person, _property, _address, _location, zeroSum, _premium, _risk, _period, _userId, _timeProvider.GetUtcNow().UtcDateTime);
            act.Should().Throw<DomainException>().WithMessage("Sum insured must be greater than zero.");
        }

        [Fact]
        public void Create_PremiumGreaterThanSumInsured_ThrowsDomainException()
        {
            var highPremium = new Money(15000m);
            Action act = () => Policy.Create("POL-1", _person, _property, _address, _location, _sumInsured, highPremium, _risk, _period, _userId, _timeProvider.GetUtcNow().UtcDateTime);
            act.Should().Throw<DomainException>().WithMessage("Premium amount must be less than the total sum insured.");
        }

        [Fact]
        public void Revise_ValidData_UpdatesPropertiesAndRaisesEvent()
        {
            var policy = Policy.Create("POL-1", _person, _property, _address, _location, _sumInsured, _premium, _risk, _period, _userId, _timeProvider.GetUtcNow().UtcDateTime);
            policy.ClearDomainEvents();

            var newPerson = new InsuredPerson("Jane", new PhoneNumber("9811111111"), new EmailAddress("jane@test.com"), "456");
            policy.Revise(newPerson, _property, _address, _location, _sumInsured, _premium, _risk, _period, _userId, _timeProvider.GetUtcNow().UtcDateTime);

            policy.InsuredPerson.Should().Be(newPerson);
            policy.DomainEvents.Should().ContainSingle(e => e is PolicyRevisedEvent);
        }

        [Fact]
        public void UpdateLocation_ValidData_UpdatesLocationAndRaisesEvent()
        {
            var policy = Policy.Create("POL-1", _person, _property, _address, _location, _sumInsured, _premium, _risk, _period, _userId, _timeProvider.GetUtcNow().UtcDateTime);
            policy.ClearDomainEvents();

            var newLocation = new Coordinates(28.0, 86.0);
            policy.UpdateLocation(newLocation, _userId, _timeProvider.GetUtcNow().UtcDateTime);

            policy.Location.Should().Be(newLocation);
            policy.DomainEvents.Should().ContainSingle(e => e is PolicyLocationUpdatedEvent);
            var ev = (PolicyLocationUpdatedEvent)policy.DomainEvents.First();
            ev.NewLocation.Should().Be(newLocation);
        }

        [Fact]
        public void Policy_UpdateLocation_NullCoordinates_ThrowsException()
        {
            var policy = Policy.Create("POL-1", _person, _property, _address, _location, _sumInsured, _premium, _risk, _period, _userId, _timeProvider.GetUtcNow().UtcDateTime);
            Action act = () => policy.UpdateLocation(null!, Guid.NewGuid(), _timeProvider.GetUtcNow().UtcDateTime);
            act.Should().Throw<ArgumentNullException>().WithParameterName("newLocation");
        }

        [Fact]
        public void Renew_ValidData_UpdatesPeriodAndPremiumAndRaisesEvent()
        {
            var policy = Policy.Create("POL-1", _person, _property, _address, _location, _sumInsured, _premium, _risk, _period, _userId, _timeProvider.GetUtcNow().UtcDateTime);
            policy.ClearDomainEvents();

            var newPeriod = new PolicyPeriod(new DateOnly(2027, 1, 2), new DateOnly(2028, 1, 2));
            var newPremium = new Money(600m);

            policy.Renew(newPeriod, newPremium, _userId, _timeProvider.GetUtcNow().UtcDateTime);

            policy.Period.Should().Be(newPeriod);
            policy.PremiumAmount.Should().Be(newPremium);
            policy.DomainEvents.Should().ContainSingle(e => e is PolicyRenewedEvent);
        }

        [Fact]
        public void Renew_OverlappingPeriod_ThrowsDomainException()
        {
            var policy = Policy.Create("POL-1", _person, _property, _address, _location, _sumInsured, _premium, _risk, _period, _userId, _timeProvider.GetUtcNow().UtcDateTime);

            var overlappingPeriod = new PolicyPeriod(new DateOnly(2026, 6, 1), new DateOnly(2027, 6, 1));

            Action act = () => policy.Renew(overlappingPeriod, _premium, _userId, _timeProvider.GetUtcNow().UtcDateTime);
            act.Should().Throw<DomainException>().WithMessage("New policy period cannot overlap with the active current period.");
        }

        [Fact]
        public void Renew_CurrencyMismatch_ThrowsDomainException()
        {
            var policy = Policy.Create("POL-1", _person, _property, _address, _location, _sumInsured, _premium, _risk, _period, _userId, _timeProvider.GetUtcNow().UtcDateTime);

            var newPeriod = new PolicyPeriod(new DateOnly(2027, 1, 2), new DateOnly(2028, 1, 2));
            var invalidPremium = new Money(600m, "USD");

            Action act = () => policy.Renew(newPeriod, invalidPremium, _userId, _timeProvider.GetUtcNow().UtcDateTime);
            act.Should().Throw<DomainException>().WithMessage("Renewed premium currency must match the sum insured currency.");
        }
    }
}

