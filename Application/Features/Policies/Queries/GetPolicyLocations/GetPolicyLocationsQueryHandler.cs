using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Policies.Queries.GetPolicyLocations
{
    public class GetPolicyLocationsQueryHandler : IRequestHandler<GetPolicyLocationsQuery, IEnumerable<PolicyLocationDto>>
    {
        private readonly IPolicyRepository _repository;

        public GetPolicyLocationsQueryHandler(IPolicyRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<PolicyLocationDto>> Handle(GetPolicyLocationsQuery request, CancellationToken cancellationToken)
        {
            var policies = await _repository.GetAllLocationsAsync(cancellationToken);
            return policies.Select(p => new PolicyLocationDto(p.Location.Latitude, p.Location.Longitude, p.PremiumAmount.Amount));
        }
    }
}