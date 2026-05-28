using System;
using System.Collections.Generic;
using Application.Common.Caching;
using MediatR;

namespace Application.Features.Lookups.Commands.CreateProvince
{
    public record CreateProvinceCommand(string Name, Guid UserId) : IRequest<Guid>, ICacheInvalidator
    {
        public IEnumerable<string> InvalidateTags => new[] { CacheKeys.Tags.Provinces, CacheKeys.Tags.ReferenceData };
    }
}