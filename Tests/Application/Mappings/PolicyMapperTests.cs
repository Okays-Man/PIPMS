using Application.Mappings;
using Domain.Entities;
using Domain.ValueObjects;
using FluentAssertions;
using System;
using Xunit;

namespace Tests.Application.Mappings
{
    public class PolicyMapperTests
    {
        private Policy CreateTestPolicy()
        {
            return Policy.Create(
                "POL-MAP-01",
                new InsuredPerson("Jane Mapper", new PhoneNumber("+977-9800000001"), new EmailAddress("jane@mapper.com"), "123-ABC"),
                new PropertyDetails(Guid.NewGuid(), "Commercial", Guid.NewGuid(), "Steel", 2010, 3, 2026),
                new Address(Guid.NewGuid(), "Bagmati", Guid.NewGuid(), "Kathmandu", Guid.NewGuid(), "KTM Metro"),
                new Coordinates(27.7, 85.3),
                new Money(1500000m),
                new Money(15000m),
                new RiskSnapshot(Guid.NewGuid(), "High"),
                new PolicyPeriod(new DateOnly(2025, 1, 1), new DateOnly(2026, 1, 1)),
                Guid.NewGuid(),
                DateTime.UtcNow
            );
        }

        [Fact]
        public void ToDto_MapsAllPropertiesCorrectly()
        {
            var policy = CreateTestPolicy();

            var dto = policy.ToDto();

            dto.Should().NotBeNull();
            dto.Id.Should().Be(policy.Id);
            dto.PolicyNumber.Should().Be(policy.PolicyNumber);
            dto.InsuredName.Should().Be(policy.InsuredPerson.Name);
            dto.ContactNumber.Should().Be(policy.InsuredPerson.ContactNumber.Value);
            dto.EmailAddress.Should().Be(policy.InsuredPerson.Email.Value);
            dto.CitizenshipNumber.Should().Be(policy.InsuredPerson.CitizenshipNumber);

            dto.PropertyTypeId.Should().Be(policy.PropertyDetails.PropertyTypeId);
            dto.PropertyTypeName.Should().Be(policy.PropertyDetails.PropertyTypeName);
            dto.YearBuilt.Should().Be(policy.PropertyDetails.YearBuilt);

            dto.ProvinceName.Should().Be(policy.Address.ProvinceName);
            dto.DistrictName.Should().Be(policy.Address.DistrictName);
            dto.MunicipalityName.Should().Be(policy.Address.MunicipalityName);

            dto.Latitude.Should().Be(policy.Location.Latitude);
            dto.Longitude.Should().Be(policy.Location.Longitude);

            dto.SumInsuredAmount.Should().Be(policy.SumInsured.Amount);
            dto.PremiumAmount.Should().Be(policy.PremiumAmount.Amount);

            dto.RiskTypeId.Should().Be(policy.Risk.RiskTypeId);
            dto.RiskTypeName.Should().Be(policy.Risk.RiskTypeName);

            dto.StartDate.Should().Be(policy.Period.StartDate);
            dto.EndDate.Should().Be(policy.Period.EndDate);
        }

        [Fact]
        public void ToSummaryDto_MapsSummaryPropertiesCorrectly()
        {
            var policy = CreateTestPolicy();

            var dto = policy.ToSummaryDto();

            dto.Should().NotBeNull();
            dto.Id.Should().Be(policy.Id);
            dto.PolicyNumber.Should().Be(policy.PolicyNumber);
            dto.InsuredName.Should().Be(policy.InsuredPerson.Name);
            dto.ProvinceName.Should().Be(policy.Address.ProvinceName);
            dto.DistrictName.Should().Be(policy.Address.DistrictName);
            dto.SumInsuredAmount.Should().Be(policy.SumInsured.Amount);
            dto.PremiumAmount.Should().Be(policy.PremiumAmount.Amount);
            dto.RiskTypeName.Should().Be(policy.Risk.RiskTypeName);
            dto.StartDate.Should().Be(policy.Period.StartDate);
            dto.EndDate.Should().Be(policy.Period.EndDate);
        }
    }
}