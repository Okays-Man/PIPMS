using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetPaginatedProvinces
{
    public record GetPaginatedProvincesQuery(int PageNumber, int PageSize, string? SearchTerm = null) : IRequest<PaginatedResult<LookupItemDto>>;
}