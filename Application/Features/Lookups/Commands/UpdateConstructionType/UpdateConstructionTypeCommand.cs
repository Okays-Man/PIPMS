using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.UpdateConstructionType
{
    public record UpdateConstructionTypeCommand(Guid Id, string Name, Guid UserId) : IRequest, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.ConstructionTypes, CacheKeys.Tags.ReferenceData };
    }
}