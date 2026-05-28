using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.CreateConstructionType
{
    public record CreateConstructionTypeCommand(string Name, Guid UserId) : IRequest<Guid>, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.ConstructionTypes, CacheKeys.Tags.ReferenceData };
    }
}