using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Queries.GetPaginatedDistricts
{
    public class GetPaginatedDistrictsQueryHandler : IRequestHandler<GetPaginatedDistrictsQuery, PaginatedResult<LocationLookupItemDto>>
    {
        private readonly IDistrictRepository _repository;
        private readonly ICacheService _cacheService;

        public GetPaginatedDistrictsQueryHandler(IDistrictRepository repository, ICacheService cacheService) 
        { 
            _repository = repository; 
            _cacheService = cacheService; 
        }

        public async Task<PaginatedResult<LocationLookupItemDto>> Handle(GetPaginatedDistrictsQuery request, CancellationToken cancellationToken)
        {
            var allItems = await _cacheService.GetOrSetAsync(
                CacheKeys.DistrictsAll(request.ProvinceId, null),
                async ct => {
                    var items = await _repository.GetAllAsync(request.ProvinceId, null, ct);
                    return items.Select(x => new LocationLookupItemDto(x.Id, x.ProvinceId, x.Name)).ToList();
                },
                TimeSpan.FromHours(1),
                new[] { CacheKeys.Tags.Districts },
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