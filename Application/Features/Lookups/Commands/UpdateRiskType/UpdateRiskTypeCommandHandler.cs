using System;
using System.Threading;
using System.Threading.Tasks;
using Domain.Exceptions;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Commands.UpdateRiskType
{
    public class UpdateRiskTypeCommandHandler : IRequestHandler<UpdateRiskTypeCommand>
    {
        private readonly IRiskTypeRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateRiskTypeCommandHandler(IRiskTypeRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UpdateRiskTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new DomainException($"RiskType with ID {request.Id} not found.");

            entity.Update(request.Name, request.UserId);
            await _repository.UpdateAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}