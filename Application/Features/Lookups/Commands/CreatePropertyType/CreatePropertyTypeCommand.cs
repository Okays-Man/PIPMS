using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.CreatePropertyType
{
    public record CreatePropertyTypeCommand(string Name, Guid UserId) : IRequest<Guid>, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.PropertyTypes, CacheKeys.Tags.ReferenceData };
    }
}