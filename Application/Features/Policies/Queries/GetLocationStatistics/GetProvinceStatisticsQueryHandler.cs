using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Features.Policies.Queries.GetPaginatedPolicies;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Policies.Queries.GetLocationStatistics
{
    public class GetProvinceStatisticsQueryHandler : IRequestHandler<GetProvinceStatisticsQuery, IEnumerable<LocationStatisticDto>>
    {
        private readonly IPolicyReadService _readService;
        private readonly ILogger<GetProvinceStatisticsQueryHandler> _logger;

        public GetProvinceStatisticsQueryHandler(IPolicyReadService readService, ILogger<GetProvinceStatisticsQueryHandler> logger)
        {
            _readService = readService;
            _logger = logger;
        }

        public async Task<IEnumerable<LocationStatisticDto>> Handle(GetProvinceStatisticsQuery request, CancellationToken cancellationToken)
        {
            _logger.LogDebug("Fetching policy statistics grouped by province.");
            return await _readService.GetStatisticsByProvinceAsync(cancellationToken);
        }
    }
}