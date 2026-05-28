using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Queries.GetPropertyTypeById
{
    public class GetPropertyTypeByIdQueryHandler : IRequestHandler<GetPropertyTypeByIdQuery, LookupItemDto?>
    {
        private readonly IPropertyTypeRepository _repository;

        public GetPropertyTypeByIdQueryHandler(IPropertyTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<LookupItemDto?> Handle(GetPropertyTypeByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken);
            return entity != null ? new LookupItemDto(entity.Id, entity.Name) : null;
        }
    }
}
