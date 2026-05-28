using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Policies.Commands.CreatePolicy
{
    public record CreatePolicyCommand(
        string PolicyNumber, string InsuredName, string ContactNumber, string EmailAddress, string CitizenshipNumber,
        Guid PropertyTypeId, Guid ConstructionTypeId, int YearBuilt, int NumberOfFloors,
        Guid ProvinceId, Guid DistrictId, Guid MunicipalityId, double Latitude, double Longitude,
        decimal SumInsuredAmount, decimal PremiumAmount, Guid RiskTypeId,
        DateOnly StartDate, DateOnly EndDate, Guid UserId
    ) : IRequest<Guid>, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.Policies, CacheKeys.Tags.Dashboard };
    }
}