using System.Threading;
using System.Threading.Tasks;
using Domain.Exceptions;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Commands.DeletePropertyType
{
    public class DeletePropertyTypeCommandHandler : IRequestHandler<DeletePropertyTypeCommand>
    {
        private readonly IPropertyTypeRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeletePropertyTypeCommandHandler(IPropertyTypeRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeletePropertyTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new DomainException($"PropertyType with ID {request.Id} not found.");

            await _repository.DeleteAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}