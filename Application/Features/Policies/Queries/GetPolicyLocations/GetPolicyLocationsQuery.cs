using System;
using System.Collections.Generic;
using Application.Common.Caching;
using Application.DTOs;
using MediatR;

namespace Application.Features.Policies.Queries.GetPolicyLocations
{
    public record GetPolicyLocationsQuery() : IRequest<IEnumerable<PolicyLocationDto>>, ICacheable
    {
        public string CacheKey => CacheKeys.PolicyLocations;
        public TimeSpan? Expiration => TimeSpan.FromMinutes(10);
        public IEnumerable<string>? Tags => new[] { CacheKeys.Tags.Dashboard };
    }
}