using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.CreateDistrict
{
    public record CreateDistrictCommand(Guid ProvinceId, string Name, Guid UserId) : IRequest<Guid>, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.Districts, CacheKeys.Tags.ReferenceData };
    }
}