using System;
using System.Collections.Generic;
using Domain.Common;
using Domain.Exceptions;

namespace Domain.ValueObjects
{
    public class RiskSnapshot : ValueObject
    {
        public Guid RiskTypeId { get; private set; }
        public string RiskTypeName { get; private set; } = null!;

        private RiskSnapshot() { }

        public RiskSnapshot(Guid riskTypeId, string riskTypeName)
        {
            if (riskTypeId == Guid.Empty) throw new DomainException("RiskTypeId is required.");
            if (string.IsNullOrWhiteSpace(riskTypeName)) throw new DomainException("RiskTypeName is required.");

            RiskTypeId = riskTypeId;
            RiskTypeName = riskTypeName;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return RiskTypeId;
            yield return RiskTypeName;
        }
    }
}