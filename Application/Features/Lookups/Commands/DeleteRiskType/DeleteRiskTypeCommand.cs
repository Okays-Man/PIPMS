using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.DeleteRiskType
{
    public record DeleteRiskTypeCommand(Guid Id) : IRequest, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.RiskTypes, CacheKeys.Tags.ReferenceData };
    }
}