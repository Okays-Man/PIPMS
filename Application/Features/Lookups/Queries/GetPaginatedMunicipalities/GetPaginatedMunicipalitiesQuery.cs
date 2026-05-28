using System;
using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetPaginatedMunicipalities
{
    public record GetPaginatedMunicipalitiesQuery(int PageNumber, int PageSize, string? SearchTerm = null, Guid? DistrictId = null) : IRequest<PaginatedResult<LocationLookupItemDto>>;
}