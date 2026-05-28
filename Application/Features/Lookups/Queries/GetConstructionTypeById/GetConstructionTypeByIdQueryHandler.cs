using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Queries.GetConstructionTypeById
{
    public class GetConstructionTypeByIdQueryHandler : IRequestHandler<GetConstructionTypeByIdQuery, LookupItemDto?>
    {
        private readonly IConstructionTypeRepository _repository;

        public GetConstructionTypeByIdQueryHandler(IConstructionTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<LookupItemDto?> Handle(GetConstructionTypeByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
            return entity != null ? new LookupItemDto(entity.Id, entity.Name) : null;
        }
    }
}
