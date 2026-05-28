using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Features.Lookups.Queries.GetReferenceData
{
    public interface IReferenceDataQueryService
    {
        Task<ReferenceDataDto> GetReferenceDataAsync(CancellationToken cancellationToken = default);
    }
}