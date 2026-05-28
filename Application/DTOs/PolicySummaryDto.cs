using System;

namespace Application.DTOs
{
    public record PolicySummaryDto(
        Guid Id,
        string PolicyNumber,
        string InsuredName,
        Guid ProvinceId,
        string ProvinceName,
        Guid DistrictId,
        string DistrictName,
        decimal SumInsuredAmount,
        decimal PremiumAmount,
        Guid RiskTypeId,
        string RiskTypeName,
        DateOnly StartDate,
        DateOnly EndDate,
        DateTime CreatedAt
    );
}