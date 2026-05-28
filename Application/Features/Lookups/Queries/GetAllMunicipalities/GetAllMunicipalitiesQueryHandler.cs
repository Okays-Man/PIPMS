using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Queries.GetAllMunicipalities
{
    public class GetAllMunicipalitiesQueryHandler : IRequestHandler<GetAllMunicipalitiesQuery, IEnumerable<LocationLookupItemDto>>
    {
        private readonly IMunicipalityRepository _repository;

        public GetAllMunicipalitiesQueryHandler(IMunicipalityRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<LocationLookupItemDto>> Handle(GetAllMunicipalitiesQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllAsync(request.DistrictId, request.SearchTerm, cancellationToken);
            return items.Select(x => new LocationLookupItemDto(x.Id, x.DistrictId, x.Name));
        }
    }
}