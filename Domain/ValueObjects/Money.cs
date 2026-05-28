using System.Collections.Generic;
using Domain.Common;
using Domain.Exceptions;

namespace Domain.ValueObjects
{
    public class Money : ValueObject
    {
        public const string DefaultCurrency = "NPR";

        public decimal Amount { get; private set; }
        public string Currency { get; private set; } = null!;

        private Money() { }

        public Money(decimal amount, string currency = DefaultCurrency)
        {
            if (amount < 0)
                throw new DomainException("Amount cannot be negative.");

            if (string.IsNullOrWhiteSpace(currency))
                throw new DomainException("Currency format is invalid.");

            Amount = amount;
            Currency = currency.ToUpperInvariant();
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Amount;
            yield return Currency;
        }
    }
}