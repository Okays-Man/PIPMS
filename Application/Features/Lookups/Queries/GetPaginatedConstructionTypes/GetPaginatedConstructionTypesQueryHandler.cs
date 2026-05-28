using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Queries.GetPaginatedConstructionTypes
{
    public class GetPaginatedConstructionTypesQueryHandler : IRequestHandler<GetPaginatedConstructionTypesQuery, PaginatedResult<LookupItemDto>>
    {
        private readonly IConstructionTypeRepository _repository;
        private readonly ICacheService _cacheService;

        public GetPaginatedConstructionTypesQueryHandler(IConstructionTypeRepository repository, ICacheService cacheService) 
        { 
            _repository = repository; 
            _cacheService = cacheService; 
        }

        public async Task<PaginatedResult<LookupItemDto>> Handle(GetPaginatedConstructionTypesQuery request, CancellationToken cancellationToken)
        {
            var allItems = await _cacheService.GetOrSetAsync(
                CacheKeys.ConstructionTypesAll(null),
                async ct => {
                    var items = await _repository.GetAllAsync(null, ct);
                    return items.Select(x => new LookupItemDto(x.Id, x.Name)).ToList();
                },
                TimeSpan.FromHours(1),
                new[] { CacheKeys.Tags.ConstructionTypes },
                cancellationToken);
            
            var filtered = allItems.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
                filtered = filtered.Where(x => x.Name.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase));

            var totalCount = filtered.Count();
            var pagedItems = filtered.Skip((Math.Max(1, request.PageNumber) - 1) * request.PageSize).Take(request.PageSize).ToList();

            return new PaginatedResult<LookupItemDto>(pagedItems, totalCount, request.PageNumber, request.PageSize);
        }
    }
}