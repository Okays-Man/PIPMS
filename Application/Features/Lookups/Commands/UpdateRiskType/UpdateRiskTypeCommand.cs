using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.UpdateRiskType
{
    public record UpdateRiskTypeCommand(Guid Id, string Name, Guid UserId) : IRequest, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.RiskTypes, CacheKeys.Tags.ReferenceData };
    }
}