using System;
using Application.DTOs;
using MediatR;

namespace Application.Features.Policies.Queries.GetPaginatedPolicies
{
    public record GetPaginatedPoliciesQuery(
        int PageNumber,
        int PageSize,
        string? SearchTerm = null,
        Guid? ProvinceId = null,
        Guid? DistrictId = null,
        Guid? RiskTypeId = null,
        string? Cursor = null
    ) : IRequest<PaginatedResult<PolicySummaryDto>>;
}