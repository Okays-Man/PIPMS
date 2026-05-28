using System;
using System.Collections.Generic;
using Application.Common.Caching;
using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetConstructionTypeById
{
    public record GetConstructionTypeByIdQuery(Guid Id) : IRequest<LookupItemDto?>, ICacheable
    {
        public string CacheKey => CacheKeys.ConstructionTypeById(Id);
        public TimeSpan? Expiration => TimeSpan.FromHours(1);
        public IEnumerable<string>? Tags => new[] { CacheKeys.Tags.ConstructionTypes };
    }
}