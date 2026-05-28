using System.Collections.Generic;
using System.Text.RegularExpressions;
using Domain.Common;
using Domain.Exceptions;

namespace Domain.ValueObjects
{
    public partial class PhoneNumber : ValueObject
    {
        [GeneratedRegex(@"^[+]?[0-9]{1,4}?[-\s./0-9]*$")]
        private static partial Regex PhoneRegex();

        public string Value { get; }

        private PhoneNumber() { Value = string.Empty; }

        public PhoneNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Phone number is required.");

            var normalized = value.Trim();
            if (!PhoneRegex().IsMatch(normalized))
                throw new DomainException("Invalid phone format.");

            Value = normalized;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}