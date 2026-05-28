using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Queries.GetProvinceById
{
    public class GetProvinceByIdQueryHandler : IRequestHandler<GetProvinceByIdQuery, LookupItemDto?>
    {
        private readonly IProvinceRepository _repository;

        public GetProvinceByIdQueryHandler(IProvinceRepository repository)
        {
            _repository = repository;
        }

        public async Task<LookupItemDto?> Handle(GetProvinceByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
            return entity != null ? new LookupItemDto(entity.Id, entity.Name) : null;
        }
    }
}

