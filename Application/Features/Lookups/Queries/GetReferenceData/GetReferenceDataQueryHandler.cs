using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using MediatR;

namespace Application.Features.Lookups.Queries.GetReferenceData
{
    public class GetReferenceDataQueryHandler : IRequestHandler<GetReferenceDataQuery, ReferenceDataDto>
    {
        private readonly IReferenceDataQueryService _queryService;

        public GetReferenceDataQueryHandler(IReferenceDataQueryService queryService)
        {
            _queryService = queryService;
        }

        public async Task<ReferenceDataDto> Handle(GetReferenceDataQuery request, CancellationToken cancellationToken)
        {
            return await _queryService.GetReferenceDataAsync(cancellationToken);
        }
    }
}