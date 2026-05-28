using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Mappings;
using Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Policies.Queries.GetPolicyById
{
    public class GetPolicyByIdQueryHandler : IRequestHandler<GetPolicyByIdQuery, PolicyDto?>
    {
        private readonly IPolicyRepository _policyRepository;
        private readonly ILogger<GetPolicyByIdQueryHandler> _logger;

        public GetPolicyByIdQueryHandler(IPolicyRepository policyRepository, ILogger<GetPolicyByIdQueryHandler> logger)
        {
            _policyRepository = policyRepository;
            _logger = logger;
        }

        public async Task<PolicyDto?> Handle(GetPolicyByIdQuery request, CancellationToken cancellationToken)
        {
            _logger.LogDebug("Fetching policy by ID {PolicyId}.", request.Id);
            var policy = await _policyRepository.GetByIdAsync(request.Id, cancellationToken);
            return policy?.ToDto();
        }
    }
}