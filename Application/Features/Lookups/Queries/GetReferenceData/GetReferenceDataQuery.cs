using System;
using System.Collections.Generic;
using Application.Common.Caching;
using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetReferenceData
{
    public record GetReferenceDataQuery() : IRequest<ReferenceDataDto>, ICacheable
    {
        public string CacheKey => CacheKeys.ReferenceData;
        public TimeSpan? Expiration => TimeSpan.FromHours(2);
        public IEnumerable<string>? Tags => new[] { CacheKeys.Tags.ReferenceData };
    }
}