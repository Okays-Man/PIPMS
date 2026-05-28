using System;
using Domain.Common;
using Domain.Exceptions;
using Domain.ValueObjects;
using Domain.Events;

namespace Domain.Entities
{
    public class Policy : Entity, IAggregateRoot
    {
        public string PolicyNumber { get; private set; } = null!;
        public InsuredPerson InsuredPerson { get; private set; } = null!;
        public PropertyDetails PropertyDetails { get; private set; } = null!;
        public Address Address { get; private set; } = null!;
        public Coordinates Location { get; private set; } = null!;
        public Money SumInsured { get; private set; } = null!;
        public Money PremiumAmount { get; private set; } = null!;
        public RiskSnapshot Risk { get; private set; } = null!;
        public PolicyPeriod Period { get; private set; } = null!;

        private Policy() { }
        private Policy(Guid id, string policyNumber, InsuredPerson insuredPerson, PropertyDetails propertyDetails, Address address, Coordinates location, Money sumInsured, Money premiumAmount, RiskSnapshot risk, PolicyPeriod period, Guid createdBy) : base(id, createdBy)
        {
            PolicyNumber = policyNumber; InsuredPerson = insuredPerson; PropertyDetails = propertyDetails;
            Address = address; Location = location; SumInsured = sumInsured; PremiumAmount = premiumAmount; Risk = risk; Period = period;
        }

        public static Policy Create(string policyNumber, InsuredPerson insuredPerson, PropertyDetails propertyDetails, Address address, Coordinates location, Money sumInsured, Money premiumAmount, RiskSnapshot risk, PolicyPeriod period, Guid createdBy, DateTime currentTime)
        {
            ValidateCoreRequirements(policyNumber, sumInsured, premiumAmount);
            var policy = new Policy(Guid.NewGuid(), policyNumber, insuredPerson ?? throw new ArgumentNullException(nameof(insuredPerson)), propertyDetails ?? throw new ArgumentNullException(nameof(propertyDetails)), address ?? throw new ArgumentNullException(nameof(address)), location ?? throw new ArgumentNullException(nameof(location)), sumInsured, premiumAmount, risk ?? throw new ArgumentNullException(nameof(risk)), period ?? throw new ArgumentNullException(nameof(period)), createdBy);
            policy.AddDomainEvent(new PolicyCreatedEvent(policy.Id, policy.PolicyNumber, currentTime));
            return policy;
        }

        public void Revise(InsuredPerson insuredPerson, PropertyDetails propertyDetails, Address address, Coordinates location, Money sumInsured, Money premiumAmount, RiskSnapshot risk, PolicyPeriod period, Guid updatedBy, DateTime currentTime)
        {
            ValidateCoreRequirements(PolicyNumber, sumInsured, premiumAmount);
            InsuredPerson = insuredPerson ?? throw new ArgumentNullException(nameof(insuredPerson)); PropertyDetails = propertyDetails ?? throw new ArgumentNullException(nameof(propertyDetails)); Address = address ?? throw new ArgumentNullException(nameof(address)); Location = location ?? throw new ArgumentNullException(nameof(location)); SumInsured = sumInsured; PremiumAmount = premiumAmount; Risk = risk ?? throw new ArgumentNullException(nameof(risk)); Period = period ?? throw new ArgumentNullException(nameof(period)); UpdatedBy = updatedBy;
            AddDomainEvent(new PolicyRevisedEvent(Id, currentTime));
        }


        public void UpdateLocation(Coordinates newLocation, Guid updatedBy, DateTime currentTime)
        {
            Location = newLocation ?? throw new ArgumentNullException(nameof(newLocation));
            UpdatedBy = updatedBy;
            AddDomainEvent(new PolicyLocationUpdatedEvent(Id, Location, currentTime));
        }

        public void Renew(PolicyPeriod newPeriod, Money newPremium, Guid updatedBy, DateTime currentTime)
        {
            if (newPeriod == null) throw new ArgumentNullException(nameof(newPeriod));
            if (newPremium == null) throw new ArgumentNullException(nameof(newPremium));

            if (newPeriod.StartDate < Period.EndDate)
                throw new DomainException("New policy period cannot overlap with the active current period.");

            if (newPremium.Currency != SumInsured.Currency)
                throw new DomainException("Renewed premium currency must match the sum insured currency.");

            if (newPremium.Amount < 0)
                throw new DomainException("Premium amount cannot be negative.");

            if (newPremium.Amount >= SumInsured.Amount)
                throw new DomainException("Premium amount must be less than the sum insured.");

            Period = newPeriod;
            PremiumAmount = newPremium;
            UpdatedBy = updatedBy;

            AddDomainEvent(new PolicyRenewedEvent(Id, Period, PremiumAmount, currentTime));
        }

        private static void ValidateCoreRequirements(string policyNumber, Money sumInsured, Money premiumAmount)
        {
            if (string.IsNullOrWhiteSpace(policyNumber))
                throw new DomainException("Policy number is required.");

            if (sumInsured == null) throw new ArgumentNullException(nameof(sumInsured));
            if (premiumAmount == null) throw new ArgumentNullException(nameof(premiumAmount));

            if (sumInsured.Currency != premiumAmount.Currency)
                throw new DomainException("Sum insured currency and premium currency must match.");

            if (sumInsured.Amount <= 0)
                throw new DomainException("Sum insured must be greater than zero.");

            if (premiumAmount.Amount < 0)
                throw new DomainException("Premium amount cannot be negative.");

            if (premiumAmount.Amount >= sumInsured.Amount)
                throw new DomainException("Premium amount must be less than the total sum insured.");
        }
    }
}
