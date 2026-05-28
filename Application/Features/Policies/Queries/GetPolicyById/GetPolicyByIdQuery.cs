using System;
using System.Collections.Generic;
using Application.Common.Caching;
using Application.DTOs;
using MediatR;

namespace Application.Features.Policies.Queries.GetPolicyById
{
    public record GetPolicyByIdQuery(Guid Id) : IRequest<PolicyDto?>, ICacheable
    {
        public string CacheKey => CacheKeys.PolicyById(Id);
        public TimeSpan? Expiration => TimeSpan.FromMinutes(15);
        public IEnumerable<string>? Tags => null;
    }
}