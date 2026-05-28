using Domain.Exceptions;
using Domain.ValueObjects;
using FluentAssertions;
using System;
using Xunit;

namespace Tests.Domain.ValueObjects
{
    public class InsuredPersonTests
    {
        [Theory]
        [InlineData("", "123-456", "Insured name is required.")]
        [InlineData("John Doe", "", "Citizenship or identity ID number is required.")]
        public void Constructor_InvalidData_ThrowsDomainException(string name, string citizenship, string expectedMessage)
        {
            var phone = new PhoneNumber("9841234567");
            var email = new EmailAddress("test@test.com");
            Action act = () => new InsuredPerson(name, phone, email, citizenship);
            act.Should().Throw<DomainException>().WithMessage(expectedMessage);
        }

        [Fact]
        public void Constructor_NullPhoneOrEmail_ThrowsArgumentNullException()
        {
            Action actPhone = () => new InsuredPerson("Name", null!, new EmailAddress("test@test.com"), "123");
            actPhone.Should().Throw<ArgumentNullException>();

            Action actEmail = () => new InsuredPerson("Name", new PhoneNumber("1234"), null!, "123");
            actEmail.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void Constructor_ValidData_CreatesInsuredPerson()
        {
            var phone = new PhoneNumber("+977-9841234567");
            var email = new EmailAddress("JANE@TEST.COM");
            var person = new InsuredPerson(" Jane Doe ", phone, email, " 27-01-79-111 ");

            person.Name.Should().Be("Jane Doe");
            person.ContactNumber.Value.Should().Be("+977-9841234567");
            person.Email.Value.Should().Be("jane@test.com");
            person.CitizenshipNumber.Should().Be("27-01-79-111");
        }

        [Fact]
        public void Equals_SameValues_ReturnsTrue()
        {
            var p1 = new InsuredPerson("Jane Doe", new PhoneNumber("9841234567"), new EmailAddress("jane@test.com"), "123");
            var p2 = new InsuredPerson("Jane Doe", new PhoneNumber("9841234567"), new EmailAddress("jane@test.com"), "123");
            p1.Should().Be(p2);
        }
    }
}