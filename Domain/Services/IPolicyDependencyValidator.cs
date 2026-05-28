using System;
using System.Threading;
using System.Threading.Tasks;

namespace Domain.Services
{
    public record PolicyDependencies(string ProvinceName, string DistrictName, string MunicipalityName, string PropertyTypeName, string ConstructionTypeName, string RiskTypeName);

    public interface IPolicyDependencyValidator
    {
        Task<PolicyDependencies> ValidateAndGetDependenciesAsync(
            Guid provinceId, Guid districtId, Guid municipalityId,
            Guid propertyTypeId, Guid constructionTypeId, Guid riskTypeId,
            CancellationToken cancellationToken = default);
    }
}