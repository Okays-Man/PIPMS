using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Features.Policies.Queries.GetPaginatedPolicies;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Policies.Queries.GetLocationStatistics
{
    public class GetDistrictStatisticsQueryHandler : IRequestHandler<GetDistrictStatisticsQuery, IEnumerable<LocationStatisticDto>>
    {
        private readonly IPolicyReadService _readService;
        private readonly ILogger<GetDistrictStatisticsQueryHandler> _logger;

        public GetDistrictStatisticsQueryHandler(IPolicyReadService readService, ILogger<GetDistrictStatisticsQueryHandler> logger)
        {
            _readService = readService;
            _logger = logger;
        }

        public async Task<IEnumerable<LocationStatisticDto>> Handle(GetDistrictStatisticsQuery request, CancellationToken cancellationToken)
        {
            _logger.LogDebug("Fetching policy statistics grouped by district.");
            return await _readService.GetStatisticsByDistrictAsync(cancellationToken);
        }
    }
}