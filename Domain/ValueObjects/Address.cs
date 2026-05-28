using System;
using System.Collections.Generic;
using Domain.Common;
using Domain.Exceptions;

namespace Domain.ValueObjects
{
    public class Address : ValueObject
    {
        public Guid ProvinceId { get; private set; }
        public string ProvinceName { get; private set; } = null!;
        public Guid DistrictId { get; private set; }
        public string DistrictName { get; private set; } = null!;
        public Guid MunicipalityId { get; private set; }
        public string MunicipalityName { get; private set; } = null!;

        private Address() { }

        public Address(Guid provinceId, string provinceName, Guid districtId, string districtName, Guid municipalityId, string municipalityName)
        {
            if (provinceId == Guid.Empty || string.IsNullOrWhiteSpace(provinceName)) throw new DomainException("Valid Province is required.");
            if (districtId == Guid.Empty || string.IsNullOrWhiteSpace(districtName)) throw new DomainException("Valid District is required.");
            if (municipalityId == Guid.Empty || string.IsNullOrWhiteSpace(municipalityName)) throw new DomainException("Valid Municipality is required.");

            ProvinceId = provinceId;
            ProvinceName = provinceName.Trim();
            DistrictId = districtId;
            DistrictName = districtName.Trim();
            MunicipalityId = municipalityId;
            MunicipalityName = municipalityName.Trim();
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return ProvinceId;
            yield return ProvinceName;
            yield return DistrictId;
            yield return DistrictName;
            yield return MunicipalityId;
            yield return MunicipalityName;
        }
    }
}