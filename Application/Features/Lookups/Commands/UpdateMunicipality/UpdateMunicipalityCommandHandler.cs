using System;
using System.Threading;
using System.Threading.Tasks;
using Domain.Exceptions;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Commands.UpdateMunicipality
{
    public class UpdateMunicipalityCommandHandler : IRequestHandler<UpdateMunicipalityCommand>
    {
        private readonly IMunicipalityRepository _municipalityRepository;
        private readonly IDistrictRepository _districtRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateMunicipalityCommandHandler(IMunicipalityRepository municipalityRepository, IDistrictRepository districtRepository, IUnitOfWork unitOfWork)
        {
            _municipalityRepository = municipalityRepository;
            _districtRepository = districtRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateMunicipalityCommand request, CancellationToken cancellationToken)
        {
            var entity = await _municipalityRepository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new DomainException($"Municipality with ID {request.Id} not found.");

            var district = await _districtRepository.GetByIdAsync(request.DistrictId, cancellationToken) 
                ?? throw new DomainException("Invalid District.");

            entity.Update(district.Id, request.Name, request.UserId);
            await _municipalityRepository.UpdateAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}