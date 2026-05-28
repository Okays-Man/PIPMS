using System;
using System.Collections.Generic;
using Application.Common.Caching;
using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetAllDistricts
{
    public record GetAllDistrictsQuery(Guid? ProvinceId = null, string? SearchTerm = null) : IRequest<IEnumerable<LocationLookupItemDto>>, ICacheable
    {
        public string CacheKey => CacheKeys.DistrictsAll(ProvinceId, SearchTerm);
        public TimeSpan? Expiration => TimeSpan.FromHours(1);
        public IEnumerable<string>? Tags => new[] { CacheKeys.Tags.Districts };
    }
}