using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.CreateMunicipality
{
    public record CreateMunicipalityCommand(Guid DistrictId, string Name, Guid UserId) : IRequest<Guid>, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.Municipalities, CacheKeys.Tags.ReferenceData };
    }
}