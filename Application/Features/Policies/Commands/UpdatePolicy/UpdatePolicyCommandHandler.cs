using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Domain.Exceptions;
using Domain.Repositories;
using Domain.Services;
using Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Policies.Commands.UpdatePolicy
{
    public class UpdatePolicyCommandHandler : IRequestHandler<UpdatePolicyCommand, Guid>
    {
        private readonly IPolicyRepository _policyRepository;
        private readonly IPolicyDependencyValidator _dependencyValidator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;
        private readonly ICacheService _cacheService;

        public UpdatePolicyCommandHandler(
            IPolicyRepository policyRepository,
            IPolicyDependencyValidator dependencyValidator,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider,
            ICacheService cacheService)
        {
            _policyRepository = policyRepository;
            _dependencyValidator = dependencyValidator;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
            _cacheService = cacheService;
        }

        public async Task<Guid> Handle(UpdatePolicyCommand request, CancellationToken cancellationToken)
        {
            var policy = await _policyRepository.GetByIdAsync(request.Id, cancellationToken);
            if (policy == null) throw new DomainException($"Policy with ID {request.Id} not found.");

            var dependencies = await _dependencyValidator.ValidateAndGetDependenciesAsync(
                request.ProvinceId, request.DistrictId, request.MunicipalityId,
                request.PropertyTypeId, request.ConstructionTypeId, request.RiskTypeId,
                cancellationToken);

            int currentYear = _timeProvider.GetUtcNow().Year;

            policy.Revise(
                new InsuredPerson(request.InsuredName, new PhoneNumber(request.ContactNumber), new EmailAddress(request.EmailAddress), request.CitizenshipNumber),
                new PropertyDetails(request.PropertyTypeId, dependencies.PropertyTypeName, request.ConstructionTypeId, dependencies.ConstructionTypeName, request.YearBuilt, request.NumberOfFloors, currentYear),
                new Address(request.ProvinceId, dependencies.ProvinceName, request.DistrictId, dependencies.DistrictName, request.MunicipalityId, dependencies.MunicipalityName),
                new Coordinates(request.Latitude, request.Longitude),
                new Money(request.SumInsuredAmount), new Money(request.PremiumAmount),
                new RiskSnapshot(request.RiskTypeId, dependencies.RiskTypeName),
                new PolicyPeriod(request.StartDate, request.EndDate),
                request.UserId, _timeProvider.GetUtcNow().UtcDateTime);

            await _policyRepository.UpdateAsync(policy, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _cacheService.RemoveAsync(CacheKeys.PolicyById(policy.Id), cancellationToken);
            await _cacheService.RemoveAsync(CacheKeys.PolicyByNumber(policy.PolicyNumber), cancellationToken);

            return policy.Id;
        }
    }
}