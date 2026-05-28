using System;
using System.Threading;
using System.Threading.Tasks;
using Domain.Exceptions;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Commands.UpdateDistrict
{
    public class UpdateDistrictCommandHandler : IRequestHandler<UpdateDistrictCommand>
    {
        private readonly IDistrictRepository _districtRepository;
        private readonly IProvinceRepository _provinceRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateDistrictCommandHandler(IDistrictRepository districtRepository, IProvinceRepository provinceRepository, IUnitOfWork unitOfWork)
        {
            _districtRepository = districtRepository;
            _provinceRepository = provinceRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateDistrictCommand request, CancellationToken cancellationToken)
        {
            var entity = await _districtRepository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new DomainException($"District with ID {request.Id} not found.");

            var province = await _provinceRepository.GetByIdAsync(request.ProvinceId, cancellationToken) 
                ?? throw new DomainException("Invalid Province.");

            entity.Update(province.Id, request.Name, request.UserId);
            await _districtRepository.UpdateAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}