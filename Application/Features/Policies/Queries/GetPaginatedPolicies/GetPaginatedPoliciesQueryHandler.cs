using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Application.DTOs;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Policies.Queries.GetPaginatedPolicies
{
    public class GetPaginatedPoliciesQueryHandler : IRequestHandler<GetPaginatedPoliciesQuery, PaginatedResult<PolicySummaryDto>>
    {
        private readonly IPolicyReadService _readService;
        private readonly ICacheService _cacheService;
        private readonly ILogger<GetPaginatedPoliciesQueryHandler> _logger;

        public GetPaginatedPoliciesQueryHandler(IPolicyReadService readService, ICacheService cacheService, ILogger<GetPaginatedPoliciesQueryHandler> logger)
        {
            _readService = readService;
            _cacheService = cacheService;
            _logger = logger;
        }

        public async Task<PaginatedResult<PolicySummaryDto>> Handle(GetPaginatedPoliciesQuery request, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                return await _readService.GetPaginatedPolicySummariesAsync(
                    request.PageNumber, request.PageSize, request.SearchTerm, request.ProvinceId, request.DistrictId, request.RiskTypeId, request.Cursor, cancellationToken);
            }

            var cacheKey = CacheKeys.PolicyPaginated(request.PageNumber, request.PageSize, request.ProvinceId, request.DistrictId, request.RiskTypeId, request.Cursor);

            return await _cacheService.GetOrSetAsync(
                cacheKey,
                async (ct) => await _readService.GetPaginatedPolicySummariesAsync(
                    request.PageNumber, request.PageSize, null, request.ProvinceId, request.DistrictId, request.RiskTypeId, request.Cursor, ct),
                TimeSpan.FromMinutes(15),
                new[] { CacheKeys.Tags.Policies },
                cancellationToken);
        }
    }
}