using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.UpdatePropertyType
{
    public record UpdatePropertyTypeCommand(Guid Id, string Name, Guid UserId) : IRequest, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.PropertyTypes, CacheKeys.Tags.ReferenceData };
    }
}