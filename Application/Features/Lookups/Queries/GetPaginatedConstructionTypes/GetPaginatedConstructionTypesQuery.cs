using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetPaginatedConstructionTypes
{
    public record GetPaginatedConstructionTypesQuery(int PageNumber, int PageSize, string? SearchTerm = null) : IRequest<PaginatedResult<LookupItemDto>>;
}