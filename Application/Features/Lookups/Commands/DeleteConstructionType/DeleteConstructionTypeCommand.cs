using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.DeleteConstructionType
{
    public record DeleteConstructionTypeCommand(Guid Id) : IRequest, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.ConstructionTypes, CacheKeys.Tags.ReferenceData };
    }
}