using System;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Commands.CreateRiskType
{
    public class CreateRiskTypeCommandHandler : IRequestHandler<CreateRiskTypeCommand, Guid>
    {
        private readonly IRiskTypeRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateRiskTypeCommandHandler(IRiskTypeRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateRiskTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = new RiskType(Guid.NewGuid(), request.Name, request.UserId);
            await _repository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }
    }
}