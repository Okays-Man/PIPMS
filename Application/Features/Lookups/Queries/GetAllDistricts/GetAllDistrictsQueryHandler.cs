using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Queries.GetAllDistricts
{
    public class GetAllDistrictsQueryHandler : IRequestHandler<GetAllDistrictsQuery, IEnumerable<LocationLookupItemDto>>
    {
        private readonly IDistrictRepository _repository;

        public GetAllDistrictsQueryHandler(IDistrictRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<LocationLookupItemDto>> Handle(GetAllDistrictsQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllAsync(request.ProvinceId, request.SearchTerm, cancellationToken);
            return items.Select(x => new LocationLookupItemDto(x.Id, x.ProvinceId, x.Name));
        }
    }
}