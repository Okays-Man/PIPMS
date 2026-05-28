using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Domain.Exceptions;
using Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Policies.Commands.DeletePolicy
{
    public class DeletePolicyCommandHandler : IRequestHandler<DeletePolicyCommand>
    {
        private readonly IPolicyRepository _policyRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeletePolicyCommandHandler> _logger;
        private readonly ICacheService _cacheService;

        public DeletePolicyCommandHandler(IPolicyRepository policyRepository, IUnitOfWork unitOfWork, ILogger<DeletePolicyCommandHandler> logger, ICacheService cacheService)
        {
            _policyRepository = policyRepository ?? throw new ArgumentNullException(nameof(policyRepository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
        }

        public async Task Handle(DeletePolicyCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Attempting to delete policy {PolicyId}.", request.Id);

            var policy = await _policyRepository.GetByIdAsync(request.Id, cancellationToken);
            if (policy == null)
            {
                _logger.LogWarning("Policy deletion failed. Policy {PolicyId} was not found.", request.Id);
                throw new DomainException($"Policy with ID {request.Id} was not found.");
            }

            await _policyRepository.DeleteAsync(policy, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _cacheService.RemoveAsync(CacheKeys.PolicyById(policy.Id), cancellationToken);
            await _cacheService.RemoveAsync(CacheKeys.PolicyByNumber(policy.PolicyNumber), cancellationToken);

            _logger.LogInformation("Successfully deleted policy {PolicyId}.", request.Id);
        }
    }
}