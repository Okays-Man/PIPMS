using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetPaginatedRiskTypes
{
    public record GetPaginatedRiskTypesQuery(int PageNumber, int PageSize, string? SearchTerm = null) : IRequest<PaginatedResult<LookupItemDto>>;
}