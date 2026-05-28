using System;
using System.Collections.Generic;
using Application.Common.Caching;
using Application.DTOs;
using MediatR;

namespace Application.Features.Policies.Queries.GetLocationStatistics
{
    public record GetDistrictStatisticsQuery() : IRequest<IEnumerable<LocationStatisticDto>>, ICacheable
    {
        public string CacheKey => CacheKeys.PolicyDistrictStats;
        public TimeSpan? Expiration => TimeSpan.FromMinutes(10);
        public IEnumerable<string>? Tags => new[] { CacheKeys.Tags.Dashboard };
    }
}