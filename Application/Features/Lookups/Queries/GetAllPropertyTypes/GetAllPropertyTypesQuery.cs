using System;
using System.Collections.Generic;
using Application.Common.Caching;
using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetAllPropertyTypes
{
    public record GetAllPropertyTypesQuery(string? SearchTerm = null) : IRequest<IEnumerable<LookupItemDto>>, ICacheable
    {
        public string CacheKey => CacheKeys.PropertyTypesAll(SearchTerm);
        public TimeSpan? Expiration => TimeSpan.FromHours(1);
        public IEnumerable<string>? Tags => new[] { CacheKeys.Tags.PropertyTypes };
    }
}