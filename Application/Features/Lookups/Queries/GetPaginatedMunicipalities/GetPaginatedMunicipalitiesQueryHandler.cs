using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Queries.GetPaginatedMunicipalities
{
    public class GetPaginatedMunicipalitiesQueryHandler : IRequestHandler<GetPaginatedMunicipalitiesQuery, PaginatedResult<LocationLookupItemDto>>
    {
        private readonly IMunicipalityRepository _repository;
        private readonly ICacheService _cacheService;

        public GetPaginatedMunicipalitiesQueryHandler(IMunicipalityRepository repository, ICacheService cacheService) 
        { 
            _repository = repository; 
            _cacheService = cacheService; 
        }

        public async Task<PaginatedResult<LocationLookupItemDto>> Handle(GetPaginatedMunicipalitiesQuery request, CancellationToken cancellationToken)
        {
            var allItems = await _cacheService.GetOrSetAsync(
                CacheKeys.MunicipalitiesAll(request.DistrictId, null),
                async ct => {
                    var items = await _repository.GetAllAsync(request.DistrictId, null, ct);
                    return items.Select(x => new LocationLookupItemDto(x.Id, x.DistrictId, x.Name)).ToList();
                },
                TimeSpan.FromHours(1),
                new[] { CacheKeys.Tags.Municipalities },
                cancellationToken);
            
            var filtered = allItems.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
                filtered = filtered.Where(x => x.Name.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase));

            var totalCount = filtered.Count();
            var pagedItems = filtered.Skip((Math.Max(1, request.PageNumber) - 1) * request.PageSize).Take(request.PageSize).ToList();

            return new PaginatedResult<LocationLookupItemDto>(pagedItems, totalCount, request.PageNumber, request.PageSize);
        }
    }
}