using System;
using System.Collections.Generic;
using Domain.Common;
using Domain.Exceptions;

namespace Domain.ValueObjects
{
    public class PolicyPeriod : ValueObject
    {
        public DateOnly StartDate { get; private set; }
        public DateOnly EndDate { get; private set; }

        private PolicyPeriod() { }

        public PolicyPeriod(DateOnly startDate, DateOnly endDate)
        {
            if (endDate <= startDate)
                throw new DomainException("Policy end date must be after the start date.");

            if (startDate < new DateOnly(2000, 1, 1))
                throw new DomainException("Policy start date cannot be before year 2000.");

            StartDate = startDate;
            EndDate = endDate;
        }

        public bool IsActive(DateOnly currentDate)
        {
            return currentDate >= StartDate && currentDate <= EndDate;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return StartDate;
            yield return EndDate;
        }
    }
}