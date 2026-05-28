using System;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Commands.CreateConstructionType
{
    public class CreateConstructionTypeCommandHandler : IRequestHandler<CreateConstructionTypeCommand, Guid>
    {
        private readonly IConstructionTypeRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateConstructionTypeCommandHandler(IConstructionTypeRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateConstructionTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = new ConstructionType(Guid.NewGuid(), request.Name, request.UserId);
            await _repository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }
    }
}