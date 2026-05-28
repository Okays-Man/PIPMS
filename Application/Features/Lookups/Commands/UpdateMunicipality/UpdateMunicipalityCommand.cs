using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.UpdateMunicipality
{
    public record UpdateMunicipalityCommand(Guid Id, Guid DistrictId, string Name, Guid UserId) : IRequest, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.Municipalities, CacheKeys.Tags.ReferenceData };
    }
}