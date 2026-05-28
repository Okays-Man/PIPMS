using System;
using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetPaginatedDistricts
{
    public record GetPaginatedDistrictsQuery(int PageNumber, int PageSize, string? SearchTerm = null, Guid? ProvinceId = null) : IRequest<PaginatedResult<LocationLookupItemDto>>;
}