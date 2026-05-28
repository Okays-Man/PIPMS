using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Queries.GetAllConstructionTypes
{
    public class GetAllConstructionTypesQueryHandler : IRequestHandler<GetAllConstructionTypesQuery, IEnumerable<LookupItemDto>>
    {
        private readonly IConstructionTypeRepository _repository;

        public GetAllConstructionTypesQueryHandler(IConstructionTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<LookupItemDto>> Handle(GetAllConstructionTypesQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllAsync(request.SearchTerm, cancellationToken);
            return items.Select(x => new LookupItemDto(x.Id, x.Name));
        }
    }
}