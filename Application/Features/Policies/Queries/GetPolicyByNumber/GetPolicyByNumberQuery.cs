using System;
using System.Collections.Generic;
using Application.Common.Caching;
using Application.DTOs;
using MediatR;

namespace Application.Features.Policies.Queries.GetPolicyByNumber
{
    public record GetPolicyByNumberQuery(string PolicyNumber) : IRequest<PolicyDto?>, ICacheable
    {
        public string CacheKey => CacheKeys.PolicyByNumber(PolicyNumber);
        public TimeSpan? Expiration => TimeSpan.FromMinutes(15);
        public IEnumerable<string>? Tags => null;
    }
}