using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Queries.GetAllPropertyTypes
{
    public class GetAllPropertyTypesQueryHandler : IRequestHandler<GetAllPropertyTypesQuery, IEnumerable<LookupItemDto>>
    {
        private readonly IPropertyTypeRepository _repository;

        public GetAllPropertyTypesQueryHandler(IPropertyTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<LookupItemDto>> Handle(GetAllPropertyTypesQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllAsync(request.SearchTerm, cancellationToken);
            return items.Select(x => new LookupItemDto(x.Id, x.Name));
        }
    }
}