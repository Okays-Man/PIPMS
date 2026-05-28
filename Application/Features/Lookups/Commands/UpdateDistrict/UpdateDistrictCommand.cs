using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.UpdateDistrict
{
    public record UpdateDistrictCommand(Guid Id, Guid ProvinceId, string Name, Guid UserId) : IRequest, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.Districts, CacheKeys.Tags.ReferenceData };
    }
}