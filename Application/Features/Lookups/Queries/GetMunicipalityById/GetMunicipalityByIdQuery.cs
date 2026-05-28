using System;
using System.Collections.Generic;
using Application.Common.Caching;
using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetMunicipalityById
{
    public record GetMunicipalityByIdQuery(Guid Id) : IRequest<LocationLookupItemDto?>, ICacheable
    {
        public string CacheKey => CacheKeys.MunicipalityById(Id);
        public TimeSpan? Expiration => TimeSpan.FromHours(1);
        public IEnumerable<string>? Tags => new[] { CacheKeys.Tags.Municipalities };
    }
}