using System;
using System.Collections.Generic;
using Application.Common.Caching;
using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetRiskTypeById
{
    public record GetRiskTypeByIdQuery(Guid Id) : IRequest<LookupItemDto?>, ICacheable
    {
        public string CacheKey => CacheKeys.RiskTypeById(Id);
        public TimeSpan? Expiration => TimeSpan.FromHours(1);
        public IEnumerable<string>? Tags => new[] { CacheKeys.Tags.RiskTypes };
    }
}