using System;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;
using Domain.Exceptions;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Commands.CreateMunicipality
{
    public class CreateMunicipalityCommandHandler : IRequestHandler<CreateMunicipalityCommand, Guid>
    {
        private readonly IMunicipalityRepository _municipalityRepository;
        private readonly IDistrictRepository _districtRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateMunicipalityCommandHandler(IMunicipalityRepository municipalityRepository, IDistrictRepository districtRepository, IUnitOfWork unitOfWork)
        {
            _municipalityRepository = municipalityRepository;
            _districtRepository = districtRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateMunicipalityCommand request, CancellationToken cancellationToken)
        {
            var district = await _districtRepository.GetByIdAsync(request.DistrictId, cancellationToken) 
                ?? throw new DomainException("Invalid District.");

            var entity = new Municipality(Guid.NewGuid(), district.Id, request.Name, request.UserId);
            await _municipalityRepository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }
    }
}