using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Features.Policies.Queries.GetPaginatedPolicies
{
    public interface IPolicyReadService
    {
        Task<PaginatedResult<PolicySummaryDto>> GetPaginatedPolicySummariesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            Guid? provinceId = null,
            Guid? districtId = null,
            Guid? riskTypeId = null,
            string? cursor = null,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<LocationStatisticDto>> GetStatisticsByProvinceAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<LocationStatisticDto>> GetStatisticsByDistrictAsync(CancellationToken cancellationToken = default);
    }
}