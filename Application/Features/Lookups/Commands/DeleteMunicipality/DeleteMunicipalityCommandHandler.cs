using System.Threading;
using System.Threading.Tasks;
using Domain.Exceptions;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Commands.DeleteMunicipality
{
    public class DeleteMunicipalityCommandHandler : IRequestHandler<DeleteMunicipalityCommand>
    {
        private readonly IMunicipalityRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteMunicipalityCommandHandler(IMunicipalityRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteMunicipalityCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new DomainException($"Municipality with ID {request.Id} not found.");

            await _repository.DeleteAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}