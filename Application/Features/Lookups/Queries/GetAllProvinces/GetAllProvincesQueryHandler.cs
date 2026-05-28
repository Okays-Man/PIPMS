using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Queries.GetAllProvinces
{
    public class GetAllProvincesQueryHandler : IRequestHandler<GetAllProvincesQuery, IEnumerable<LookupItemDto>>
    {
        private readonly IProvinceRepository _repository;

        public GetAllProvincesQueryHandler(IProvinceRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<LookupItemDto>> Handle(GetAllProvincesQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllAsync(request.SearchTerm, cancellationToken);
            return items.Select(x => new LookupItemDto(x.Id, x.Name));
        }
    }
}