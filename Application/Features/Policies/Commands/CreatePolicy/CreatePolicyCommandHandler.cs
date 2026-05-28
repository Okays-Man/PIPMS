using System;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Repositories;
using Domain.Services;
using Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Policies.Commands.CreatePolicy
{
    public class CreatePolicyCommandHandler : IRequestHandler<CreatePolicyCommand, Guid>
    {
        private readonly IPolicyRepository _policyRepository;
        private readonly IPolicyDependencyValidator _dependencyValidator;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public CreatePolicyCommandHandler(
            IPolicyRepository policyRepository,
            IPolicyDependencyValidator dependencyValidator,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider)
        {
            _policyRepository = policyRepository;
            _dependencyValidator = dependencyValidator;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async Task<Guid> Handle(CreatePolicyCommand request, CancellationToken cancellationToken)
        {
            var existingPolicy = await _policyRepository.GetByPolicyNumberAsync(request.PolicyNumber, cancellationToken);
            if (existingPolicy != null) throw new DomainException($"Policy with number {request.PolicyNumber} already exists.");

            var dependencies = await _dependencyValidator.ValidateAndGetDependenciesAsync(
                request.ProvinceId, request.DistrictId, request.MunicipalityId,
                request.PropertyTypeId, request.ConstructionTypeId, request.RiskTypeId,
                cancellationToken);

            int currentYear = _timeProvider.GetUtcNow().Year;

            var policy = Policy.Create(
                request.PolicyNumber,
                new InsuredPerson(request.InsuredName, new PhoneNumber(request.ContactNumber), new EmailAddress(request.EmailAddress), request.CitizenshipNumber),
                new PropertyDetails(request.PropertyTypeId, dependencies.PropertyTypeName, request.ConstructionTypeId, dependencies.ConstructionTypeName, request.YearBuilt, request.NumberOfFloors, currentYear),
                new Address(request.ProvinceId, dependencies.ProvinceName, request.DistrictId, dependencies.DistrictName, request.MunicipalityId, dependencies.MunicipalityName),
                new Coordinates(request.Latitude, request.Longitude),
                new Money(request.SumInsuredAmount), new Money(request.PremiumAmount),
                new RiskSnapshot(request.RiskTypeId, dependencies.RiskTypeName),
                new PolicyPeriod(request.StartDate, request.EndDate),
                request.UserId, _timeProvider.GetUtcNow().UtcDateTime);

            await _policyRepository.AddAsync(policy, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return policy.Id;
        }
    }
}