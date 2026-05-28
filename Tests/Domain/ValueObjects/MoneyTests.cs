using Domain.Exceptions;
using Domain.ValueObjects;
using FluentAssertions;
using System;
using Xunit;

namespace Tests.Domain.ValueObjects
{
    public class MoneyTests
    {
        [Fact]
        public void Constructor_NegativeAmount_ThrowsDomainException()
        {
            Action act = () => new Money(-1m, "NPR");
            act.Should().Throw<DomainException>().WithMessage("Amount cannot be negative.");
        }

        [Fact]
        public void Constructor_InvalidCurrency_ThrowsDomainException()
        {
            Action act = () => new Money(100m, "   ");
            act.Should().Throw<DomainException>().WithMessage("Currency format is invalid.");
        }

        [Fact]
        public void Constructor_ValidData_CreatesMoney()
        {
            var money = new Money(150.5m, "usd");
            money.Amount.Should().Be(150.5m);
            money.Currency.Should().Be("USD"); // verifies uppercase conversion
        }

        [Fact]
        public void Equals_SameValues_ReturnsTrue()
        {
            var m1 = new Money(100m, "NPR");
            var m2 = new Money(100m, "NPR");
            m1.Should().Be(m2);
        }

        [Fact]
        public void Money_CurrenciesAreCaseInsensitive_EvaluatesToEqual()
        {
            var moneyUsdLower = new Money(100m, "usd");
            var moneyUsdUpper = new Money(100m, "USD");

            moneyUsdLower.Should().Be(moneyUsdUpper);
            moneyUsdLower.Currency.Should().Be("USD");
        }
    }
}