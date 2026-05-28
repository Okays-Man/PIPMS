using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.DeletePropertyType
{
    public record DeletePropertyTypeCommand(Guid Id) : IRequest, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.PropertyTypes, CacheKeys.Tags.ReferenceData };
    }
}