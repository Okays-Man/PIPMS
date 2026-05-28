using System.Threading;
using System.Threading.Tasks;
using Domain.Exceptions;
using Domain.Repositories;
using Domain.Services;
using MediatR;

namespace Application.Features.Lookups.Commands.DeleteDistrict
{
    public class DeleteDistrictCommandHandler : IRequestHandler<DeleteDistrictCommand>
    {
        private readonly IDistrictRepository _repository;
        private readonly DistrictDeletionDomainService _domainService;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteDistrictCommandHandler(
            IDistrictRepository repository,
            DistrictDeletionDomainService domainService,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _domainService = domainService;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteDistrictCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new DomainException($"District with ID {request.Id} not found.");

            await _domainService.ValidateDeletionAsync(request.Id, cancellationToken);

            await _repository.DeleteAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}