using System;
using System.Collections.Generic;
using Domain.Common;
using Domain.Exceptions;

namespace Domain.ValueObjects
{
    public class InsuredPerson : ValueObject
    {
        public string Name { get; private set; } = null!;
        public PhoneNumber ContactNumber { get; private set; } = null!;
        public EmailAddress Email { get; private set; } = null!;
        public string CitizenshipNumber { get; private set; } = null!;

        private InsuredPerson() { } 

        public InsuredPerson(string name, PhoneNumber contactNumber, EmailAddress email, string citizenshipNumber)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Insured name is required.");

            if (string.IsNullOrWhiteSpace(citizenshipNumber))
                throw new DomainException("Citizenship or identity ID number is required.");

            Name = name.Trim();
            ContactNumber = contactNumber ?? throw new ArgumentNullException(nameof(contactNumber));
            Email = email ?? throw new ArgumentNullException(nameof(email));
            CitizenshipNumber = citizenshipNumber.Trim();
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Name;
            yield return ContactNumber;
            yield return Email;
            yield return CitizenshipNumber;
        }
    }
}