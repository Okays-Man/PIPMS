using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Queries.GetPaginatedPropertyTypes
{
    public class GetPaginatedPropertyTypesQueryHandler : IRequestHandler<GetPaginatedPropertyTypesQuery, PaginatedResult<LookupItemDto>>
    {
        private readonly IPropertyTypeRepository _repository;
        private readonly ICacheService _cacheService;

        public GetPaginatedPropertyTypesQueryHandler(IPropertyTypeRepository repository, ICacheService cacheService) 
        { 
            _repository = repository; 
            _cacheService = cacheService; 
        }

        public async Task<PaginatedResult<LookupItemDto>> Handle(GetPaginatedPropertyTypesQuery request, CancellationToken cancellationToken)
        {
            var allItems = await _cacheService.GetOrSetAsync(
                CacheKeys.PropertyTypesAll(null),
                async ct => {
                    var items = await _repository.GetAllAsync(null, ct);
                    return items.Select(x => new LookupItemDto(x.Id, x.Name)).ToList();
                },
                TimeSpan.FromHours(1),
                new[] { CacheKeys.Tags.PropertyTypes },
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