using Domain.Exceptions;
using Domain.ValueObjects;

namespace Tests.Domain.ValueObjects
{
    public class PolicyPeriodTests
    {
        [Fact]
        public void Constructor_EndDateBeforeStartDate_ThrowsDomainException()
        {
            var start = new DateOnly(2026, 1, 1);
            var end = new DateOnly(2025, 1, 1);

            Action act = () => new PolicyPeriod(start, end);
            act.Should().Throw<DomainException>().WithMessage("Policy end date must be after the start date.");
        }

        [Fact]
        public void Constructor_StartDateBefore2000_ThrowsDomainException()
        {
            var start = new DateOnly(1999, 12, 31);
            var end = new DateOnly(2025, 1, 1);

            Action act = () => new PolicyPeriod(start, end);
            act.Should().Throw<DomainException>().WithMessage("Policy start date cannot be before year 2000.");
        }

        [Fact]
        public void IsActive_CurrentDateWithinPeriod_ReturnsTrue()
        {
            var period = new PolicyPeriod(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1));
            
            period.IsActive(new DateOnly(2026, 6, 1)).Should().BeTrue();
            period.IsActive(new DateOnly(2026, 1, 1)).Should().BeTrue();
            period.IsActive(new DateOnly(2027, 1, 1)).Should().BeTrue();
        }

        [Fact]
        public void IsActive_CurrentDateOutsidePeriod_ReturnsFalse()
        {
            var period = new PolicyPeriod(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1));
            
            period.IsActive(new DateOnly(2025, 12, 31)).Should().BeFalse();
            period.IsActive(new DateOnly(2027, 1, 2)).Should().BeFalse();
        }

        [Fact]
        public void Equals_SameValues_ReturnsTrue()
        {
            var p1 = new PolicyPeriod(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1));
            var p2 = new PolicyPeriod(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1));
            p1.Should().Be(p2);
        }
    }
}