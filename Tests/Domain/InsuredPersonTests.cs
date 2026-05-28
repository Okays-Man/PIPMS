using Domain.Exceptions;
using Domain.ValueObjects;
using FluentAssertions;
using System;
using Xunit;

namespace Tests.Domain
{
    public class InsuredPersonTests
    {
        [Theory]
        [InlineData("", "123-456", "Insured name is required.")]
        [InlineData("John Doe", "", "Citizenship or identity ID number is required.")]
        public void Constructor_WithInvalidData_ShouldThrowDomainException(string name, string citizenship, string expectedMessage)
        {
            var phone = new PhoneNumber("9841234567");
            var email = new EmailAddress("test@test.com");
            Action act = () => new InsuredPerson(name, phone, email, citizenship);

            act.Should().Throw<DomainException>().WithMessage(expectedMessage);
        }

        [Fact]
        public void Constructor_WithValidData_ShouldCreateInsuredPerson()
        {
            var phone = new PhoneNumber("+977-9841234567");
            var email = new EmailAddress("JANE@test.com");
            var person = new InsuredPerson("Jane Doe", phone, email, "27-01-79-111");

            person.Name.Should().Be("Jane Doe");
            person.ContactNumber.Value.Should().Be("+977-9841234567");
            person.Email.Value.Should().Be("jane@test.com");
            person.CitizenshipNumber.Should().Be("27-01-79-111");
        }
    }
}