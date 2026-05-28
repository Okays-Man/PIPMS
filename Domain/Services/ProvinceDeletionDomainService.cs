using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Domain.Exceptions;
using Domain.Repositories;

namespace Domain.Services
{
    public class ProvinceDeletionDomainService
    {
        private readonly IDistrictRepository _districtRepository;

        public ProvinceDeletionDomainService(IDistrictRepository districtRepository)
        {
            _districtRepository = districtRepository;
        }

        public async Task ValidateDeletionAsync(Guid provinceId, CancellationToken cancellationToken = default)
        {
            var districts = await _districtRepository.GetAllAsync(provinceId: provinceId, cancellationToken: cancellationToken);
            if (districts.Any())
            {
                throw new DomainException("Cannot delete Province because it is currently referenced by one or more Districts.");
            }
        }
    }
}