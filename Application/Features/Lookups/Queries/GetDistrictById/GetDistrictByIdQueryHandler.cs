using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Queries.GetDistrictById
{
    public class GetDistrictByIdQueryHandler : IRequestHandler<GetDistrictByIdQuery, LocationLookupItemDto?>
    {
        private readonly IDistrictRepository _repository;

        public GetDistrictByIdQueryHandler(IDistrictRepository repository)
        {
            _repository = repository;
        }

        public async Task<LocationLookupItemDto?> Handle(GetDistrictByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
            return entity != null ? new LocationLookupItemDto(entity.Id, entity.ProvinceId, entity.Name) : null;
        }
    }
}
