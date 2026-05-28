using System;
using System.Threading;
using System.Threading.Tasks;
using Domain.Exceptions;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Commands.UpdatePropertyType
{
    public class UpdatePropertyTypeCommandHandler : IRequestHandler<UpdatePropertyTypeCommand>
    {
        private readonly IPropertyTypeRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdatePropertyTypeCommandHandler(IPropertyTypeRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdatePropertyTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new DomainException($"PropertyType with ID {request.Id} not found.");

            entity.Update(request.Name, request.UserId);
            await _repository.UpdateAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}