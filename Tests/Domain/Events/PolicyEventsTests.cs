using Domain.Events;
using Domain.ValueObjects;

namespace Tests.Domain.Events
{
    public class PolicyEventsTests
    {
        [Fact]
        public void PolicyCreatedEvent_PropertiesSetCorrectly()
        {
            var policyId = Guid.NewGuid();
            var policyNumber = "POL-99";
            var occurredOn = DateTime.UtcNow;

            var ev = new PolicyCreatedEvent(policyId, policyNumber, occurredOn);

            ev.PolicyId.Should().Be(policyId);
            ev.PolicyNumber.Should().Be(policyNumber);
            ev.OccurredOn.Should().Be(occurredOn);
        }

        [Fact]
        public void PolicyLocationUpdatedEvent_PropertiesSetCorrectly()
        {
            var policyId = Guid.NewGuid();
            var coords = new Coordinates(27.5, 85.5);
            var occurredOn = DateTime.UtcNow;

            var ev = new PolicyLocationUpdatedEvent(policyId, coords, occurredOn);

            ev.PolicyId.Should().Be(policyId);
            ev.NewLocation.Should().Be(coords);
            ev.OccurredOn.Should().Be(occurredOn);
        }
    }
}

