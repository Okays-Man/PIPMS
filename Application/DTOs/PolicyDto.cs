using System;

namespace Application.DTOs
{
    public record PolicyDto(
        Guid Id,
        string PolicyNumber,
        string InsuredName,
        string ContactNumber,
        string EmailAddress,
        string CitizenshipNumber,
        Guid PropertyTypeId,
        string PropertyTypeName,
        Guid ConstructionTypeId,
        string ConstructionTypeName,
        int YearBuilt,
        int NumberOfFloors,
        Guid ProvinceId,
        string ProvinceName,
        Guid DistrictId,
        string DistrictName,
        Guid MunicipalityId,
        string MunicipalityName,
        double Latitude,
        double Longitude,
        decimal SumInsuredAmount,
        decimal PremiumAmount,
        Guid RiskTypeId,
        string RiskTypeName,
        DateOnly StartDate,
        DateOnly EndDate,
        Guid CreatedBy,
        DateTime CreatedAt,
        Guid? UpdatedBy,
        DateTime? UpdatedAt
    );
}