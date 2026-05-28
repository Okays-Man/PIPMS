using Domain.Exceptions;
using Domain.ValueObjects;
using FluentAssertions;
using System;
using Xunit;

namespace Tests.Domain.ValueObjects
{
    public class PhoneNumberTests
    {
        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void Constructor_EmptyPhone_ThrowsDomainException(string? phone)
        {
            Action act = () => new PhoneNumber(phone!);
            act.Should().Throw<DomainException>().WithMessage("Phone number is required.");
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("++123")]
        public void Constructor_InvalidPhone_ThrowsDomainException(string phone)
        {
            Action act = () => new PhoneNumber(phone);
            act.Should().Throw<DomainException>().WithMessage("Invalid phone format.");
        }

        [Fact]
        public void Constructor_ValidPhone_CreatesProperly()
        {
            var phone = new PhoneNumber(" +977-9800000000 ");
            phone.Value.Should().Be("+977-9800000000");
        }

        [Fact]
        public void Equals_SameValue_ReturnsTrue()
        {
            var p1 = new PhoneNumber("+977-12345");
            var p2 = new PhoneNumber("+977-12345");
            p1.Should().Be(p2);
        }
    }
}