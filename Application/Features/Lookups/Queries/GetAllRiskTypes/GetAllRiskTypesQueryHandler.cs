using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Queries.GetAllRiskTypes
{
    public class GetAllRiskTypesQueryHandler : IRequestHandler<GetAllRiskTypesQuery, IEnumerable<LookupItemDto>>
    {
        private readonly IRiskTypeRepository _repository;

        public GetAllRiskTypesQueryHandler(IRiskTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<LookupItemDto>> Handle(GetAllRiskTypesQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllAsync(request.SearchTerm, cancellationToken);
            return items.Select(x => new LookupItemDto(x.Id, x.Name));
        }
    }
}
