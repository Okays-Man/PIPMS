using System.Collections.Generic;
using System.Text.RegularExpressions;
using Domain.Common;
using Domain.Exceptions;

namespace Domain.ValueObjects
{
    public partial class EmailAddress : ValueObject
    {
        [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase)]
        private static partial Regex EmailRegex();

        public string Value { get; }

        private EmailAddress() { Value = string.Empty; } 

        public EmailAddress(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Email is required.");

            var normalized = value.Trim().ToLowerInvariant();
            if (!EmailRegex().IsMatch(normalized))
                throw new DomainException("Invalid email format.");

            Value = normalized;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}