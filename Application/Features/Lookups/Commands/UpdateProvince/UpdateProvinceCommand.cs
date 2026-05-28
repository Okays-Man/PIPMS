using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.UpdateProvince
{
    public record UpdateProvinceCommand(Guid Id, string Name, Guid UserId) : IRequest, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.Provinces, CacheKeys.Tags.ReferenceData };
    }
}