using System.Threading;
using System.Threading.Tasks;
using Domain.Exceptions;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Commands.DeleteConstructionType
{
    public class DeleteConstructionTypeCommandHandler : IRequestHandler<DeleteConstructionTypeCommand>
    {
        private readonly IConstructionTypeRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteConstructionTypeCommandHandler(IConstructionTypeRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteConstructionTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new DomainException($"ConstructionType with ID {request.Id} not found.");

            await _repository.DeleteAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}