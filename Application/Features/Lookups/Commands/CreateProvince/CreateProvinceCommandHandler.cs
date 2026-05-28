using System;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;
using Domain.Repositories;
using MediatR;

namespace Application.Features.Lookups.Commands.CreateProvince
{
    public class CreateProvinceCommandHandler : IRequestHandler<CreateProvinceCommand, Guid>
    {
        private readonly IProvinceRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateProvinceCommandHandler(IProvinceRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateProvinceCommand request, CancellationToken cancellationToken)
        {
            var entity = new Province(Guid.NewGuid(), request.Name, request.UserId);
            await _repository.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }
    }
}