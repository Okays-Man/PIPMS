using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Policies.Commands.DeletePolicy
{
    public record DeletePolicyCommand(Guid Id) : IRequest, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.Policies, CacheKeys.Tags.Dashboard };
    }
}