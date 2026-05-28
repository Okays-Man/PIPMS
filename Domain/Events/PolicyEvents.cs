using System;
using Domain.Common;
using Domain.ValueObjects;

namespace Domain.Events
{
    public class PolicyCreatedEvent : IDomainEvent
    {
        public string EventType => "PolicyCreated";
        public Guid PolicyId { get; }
        public string PolicyNumber { get; }
        public DateTime OccurredOn { get; }

        public PolicyCreatedEvent(Guid policyId, string policyNumber, DateTime occurredOn)
        {
            PolicyId = policyId;
            PolicyNumber = policyNumber;
            OccurredOn = occurredOn;
        }
    }

    public class PolicyLocationUpdatedEvent : IDomainEvent
    {
        public string EventType => "PolicyLocationUpdated";
        public Guid PolicyId { get; }
        public Coordinates NewLocation { get; }
        public DateTime OccurredOn { get; }

        public PolicyLocationUpdatedEvent(Guid policyId, Coordinates newLocation, DateTime occurredOn)
        {
            PolicyId = policyId;
            NewLocation = newLocation;
            OccurredOn = occurredOn;
        }
    }

    public class PolicyRenewedEvent : IDomainEvent
    {
        public string EventType => "PolicyRenewed";
        public Guid PolicyId { get; }
        public PolicyPeriod NewPeriod { get; }
        public Money NewPremium { get; }
        public DateTime OccurredOn { get; }

        public PolicyRenewedEvent(Guid policyId, PolicyPeriod newPeriod, Money newPremium, DateTime occurredOn)
        {
            PolicyId = policyId;
            NewPeriod = newPeriod;
            NewPremium = newPremium;
            OccurredOn = occurredOn;
        }
    }

    public class PolicyRevisedEvent : IDomainEvent
    {
        public string EventType => "PolicyRevised";
        public Guid PolicyId { get; }
        public DateTime OccurredOn { get; }

        public PolicyRevisedEvent(Guid policyId, DateTime occurredOn)
        {
            PolicyId = policyId;
            OccurredOn = occurredOn;
        }
    }
}