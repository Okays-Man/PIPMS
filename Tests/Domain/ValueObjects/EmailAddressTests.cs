using Domain.Exceptions;
using Domain.ValueObjects;
using FluentAssertions;
using System;
using Xunit;

namespace Tests.Domain.ValueObjects
{
    public class EmailAddressTests
    {
        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void Constructor_EmptyEmail_ThrowsDomainException(string? email)
        {
            Action act = () => new EmailAddress(email!);
            act.Should().Throw<DomainException>().WithMessage("Email is required.");
        }

        [Theory]
        [InlineData("invalid")]
        [InlineData("invalid@")]
        [InlineData("@invalid.com")]
        [InlineData("invalid@.com")]
        public void Constructor_InvalidEmail_ThrowsDomainException(string email)
        {
            Action act = () => new EmailAddress(email);
            act.Should().Throw<DomainException>().WithMessage("Invalid email format.");
        }

        [Fact]
        public void Constructor_ValidEmail_CreatesAndNormalizes()
        {
            var email = new EmailAddress("  Test@Example.COM  ");
            email.Value.Should().Be("test@example.com");
        }

        [Fact]
        public void Equals_SameValue_ReturnsTrue()
        {
            var e1 = new EmailAddress("TEST@TEST.COM");
            var e2 = new EmailAddress("test@test.com");
            e1.Should().Be(e2);
        }
    }
}