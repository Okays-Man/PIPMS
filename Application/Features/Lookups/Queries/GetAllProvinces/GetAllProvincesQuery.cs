using System;
using System.Collections.Generic;
using Application.Common.Caching;
using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetAllProvinces
{
    public record GetAllProvincesQuery(string? SearchTerm = null) : IRequest<IEnumerable<LookupItemDto>>, ICacheable
    {
        public string CacheKey => CacheKeys.ProvincesAll(SearchTerm);
        public TimeSpan? Expiration => TimeSpan.FromHours(1);
        public IEnumerable<string>? Tags => new[] { CacheKeys.Tags.Provinces };
    }
}