using System.Threading;
using System.Threading.Tasks;
using Domain.Exceptions;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Commands.DeleteRiskType
{
    public class DeleteRiskTypeCommandHandler : IRequestHandler<DeleteRiskTypeCommand>
    {
        private readonly IRiskTypeRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteRiskTypeCommandHandler(IRiskTypeRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteRiskTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new DomainException($"RiskType with ID {request.Id} not found.");

            await _repository.DeleteAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}