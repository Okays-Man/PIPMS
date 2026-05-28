using System;
using System.Collections.Generic;
using Application.Common.Caching;
using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetPropertyTypeById
{
    public record GetPropertyTypeByIdQuery(Guid Id) : IRequest<LookupItemDto?>, ICacheable
    {
        public string CacheKey => CacheKeys.PropertyTypeById(Id);
        public TimeSpan? Expiration => TimeSpan.FromHours(1);
        public IEnumerable<string>? Tags => new[] { CacheKeys.Tags.PropertyTypes };
    }
}