using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetPaginatedPropertyTypes
{
    public record GetPaginatedPropertyTypesQuery(int PageNumber, int PageSize, string? SearchTerm = null) : IRequest<PaginatedResult<LookupItemDto>>;
}