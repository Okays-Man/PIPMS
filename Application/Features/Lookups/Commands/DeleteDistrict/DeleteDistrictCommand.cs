using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.DeleteDistrict
{
    public record DeleteDistrictCommand(Guid Id) : IRequest, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.Districts, CacheKeys.Tags.ReferenceData };
    }
}