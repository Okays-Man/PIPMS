using System;
using System.Collections.Generic;
using Application.Common.Caching;
using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetAllMunicipalities
{
    public record GetAllMunicipalitiesQuery(Guid? DistrictId = null, string? SearchTerm = null) : IRequest<IEnumerable<LocationLookupItemDto>>, ICacheable
    {
        public string CacheKey => CacheKeys.MunicipalitiesAll(DistrictId, SearchTerm);
        public TimeSpan? Expiration => TimeSpan.FromHours(1);
        public IEnumerable<string>? Tags => new[] { CacheKeys.Tags.Municipalities };
    }
}