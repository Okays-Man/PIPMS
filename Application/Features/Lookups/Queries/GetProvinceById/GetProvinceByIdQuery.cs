using System;
using System.Collections.Generic;
using Application.Common.Caching;
using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetProvinceById
{
    public record GetProvinceByIdQuery(Guid Id) : IRequest<LookupItemDto?>, ICacheable
    {
        public string CacheKey => CacheKeys.ProvinceById(Id);
        public TimeSpan? Expiration => TimeSpan.FromHours(1);
        public IEnumerable<string>? Tags => new[] { CacheKeys.Tags.Provinces };
    }
}