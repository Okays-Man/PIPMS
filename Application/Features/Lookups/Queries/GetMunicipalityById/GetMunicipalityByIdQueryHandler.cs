using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Queries.GetMunicipalityById
{
    public class GetMunicipalityByIdQueryHandler : IRequestHandler<GetMunicipalityByIdQuery, LocationLookupItemDto?>
    {
        private readonly IMunicipalityRepository _repository;

        public GetMunicipalityByIdQueryHandler(IMunicipalityRepository repository)
        {
            _repository = repository;
        }

        public async Task<LocationLookupItemDto?> Handle(GetMunicipalityByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
            return entity != null ? new LocationLookupItemDto(entity.Id, entity.DistrictId, entity.Name) : null;
        }
    }
}

