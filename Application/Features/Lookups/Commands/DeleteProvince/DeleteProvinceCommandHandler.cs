using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Domain.Exceptions;
using Domain.Repositories;
using Domain.Services;
using MediatR;

namespace Application.Features.Lookups.Commands.DeleteProvince
{
    public class DeleteProvinceCommandHandler : IRequestHandler<DeleteProvinceCommand>
    {
        private readonly IProvinceRepository _provinceRepository;
        private readonly ProvinceDeletionDomainService _domainService;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteProvinceCommandHandler(
            IProvinceRepository provinceRepository,
            ProvinceDeletionDomainService domainService,
            IUnitOfWork unitOfWork)
        {
            _provinceRepository = provinceRepository;
            _domainService = domainService;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteProvinceCommand request, CancellationToken cancellationToken)
        {
            var entity = await _provinceRepository.GetByIdAsync(request.Id, cancellationToken);
            if (entity == null)
                throw new DomainException($"Province with ID {request.Id} not found.");

            await _domainService.ValidateDeletionAsync(request.Id, cancellationToken);

            await _provinceRepository.DeleteAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}