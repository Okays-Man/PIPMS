using System;
using System.Collections.Generic;
using Application.Common.Caching;
using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetDistrictById
{
    public record GetDistrictByIdQuery(Guid Id) : IRequest<LocationLookupItemDto?>, ICacheable
    {
        public string CacheKey => CacheKeys.DistrictById(Id);
        public TimeSpan? Expiration => TimeSpan.FromHours(1);
        public IEnumerable<string>? Tags => new[] { CacheKeys.Tags.Districts };
    }
}