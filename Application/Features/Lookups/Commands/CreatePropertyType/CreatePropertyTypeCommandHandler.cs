using System;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Commands.CreatePropertyType
{
    public class CreatePropertyTypeCommandHandler : IRequestHandler<CreatePropertyTypeCommand, Guid>
    {
        private readonly IPropertyTypeRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreatePropertyTypeCommandHandler(IPropertyTypeRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreatePropertyTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = new PropertyType(Guid.NewGuid(), request.Name, request.UserId);
            await _repository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }
    }
}