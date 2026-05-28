using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Queries.GetRiskTypeById
{
    public class GetRiskTypeByIdQueryHandler : IRequestHandler<GetRiskTypeByIdQuery, LookupItemDto?>
    {
        private readonly IRiskTypeRepository _repository;

        public GetRiskTypeByIdQueryHandler(IRiskTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<LookupItemDto?> Handle(GetRiskTypeByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
            return entity != null ? new LookupItemDto(entity.Id, entity.Name) : null;
        }
    }
}