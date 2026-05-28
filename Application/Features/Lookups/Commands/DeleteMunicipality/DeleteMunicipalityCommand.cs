using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.DeleteMunicipality
{
    public record DeleteMunicipalityCommand(Guid Id) : IRequest, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.Municipalities, CacheKeys.Tags.ReferenceData };
    }
}