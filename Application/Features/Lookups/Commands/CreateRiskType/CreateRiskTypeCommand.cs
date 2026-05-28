using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.CreateRiskType
{
    public record CreateRiskTypeCommand(string Name, Guid UserId) : IRequest<Guid>, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.RiskTypes, CacheKeys.Tags.ReferenceData };
    }
}