using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Mappings;
using Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Policies.Queries.GetPolicyByNumber
{
    public class GetPolicyByNumberQueryHandler : IRequestHandler<GetPolicyByNumberQuery, PolicyDto?>
    {
        private readonly IPolicyRepository _policyRepository;
        private readonly ILogger<GetPolicyByNumberQueryHandler> _logger;

        public GetPolicyByNumberQueryHandler(IPolicyRepository policyRepository, ILogger<GetPolicyByNumberQueryHandler> logger)
        {
            _policyRepository = policyRepository;
            _logger = logger;
        }

        public async Task<PolicyDto?> Handle(GetPolicyByNumberQuery request, CancellationToken cancellationToken)
        {
            _logger.LogDebug("Fetching policy by Number {PolicyNumber}.", request.PolicyNumber);
            var policy = await _policyRepository.GetByPolicyNumberAsync(request.PolicyNumber, cancellationToken);
            return policy?.ToDto();
        }
    }
}