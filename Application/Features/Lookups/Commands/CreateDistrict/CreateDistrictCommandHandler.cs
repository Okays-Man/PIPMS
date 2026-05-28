using System;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;
using Domain.Exceptions;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Commands.CreateDistrict
{
    public class CreateDistrictCommandHandler : IRequestHandler<CreateDistrictCommand, Guid>
    {
        private readonly IDistrictRepository _districtRepository;
        private readonly IProvinceRepository _provinceRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateDistrictCommandHandler(IDistrictRepository districtRepository, IProvinceRepository provinceRepository, IUnitOfWork unitOfWork)
        {
            _districtRepository = districtRepository;
            _provinceRepository = provinceRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateDistrictCommand request, CancellationToken cancellationToken)
        {
            var province = await _provinceRepository.GetByIdAsync(request.ProvinceId, cancellationToken) 
                ?? throw new DomainException("Invalid Province.");

            var entity = new District(Guid.NewGuid(), province.Id, request.Name, request.UserId);
            await _districtRepository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }
    }
}