using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Domain.Exceptions;
using Domain.Repositories;

namespace Domain.Services
{
    public class DistrictDeletionDomainService
    {
        private readonly IMunicipalityRepository _municipalityRepository;

        public DistrictDeletionDomainService(IMunicipalityRepository municipalityRepository)
        {
            _municipalityRepository = municipalityRepository;
        }

        public async Task ValidateDeletionAsync(Guid districtId, CancellationToken cancellationToken = default)
        {
            var municipalities = await _municipalityRepository.GetAllAsync(districtId: districtId, cancellationToken: cancellationToken);
            if (municipalities.Any())
            {
                throw new DomainException("Cannot delete District because it is currently referenced by one or more Municipalities.");
            }
        }
    }
}