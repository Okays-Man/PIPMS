using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Features.Policies.Queries.GetLocationStatistics;
using Application.Features.Policies.Queries.GetPaginatedPolicies;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Tests.Application.Policies.Queries
{
    public class GetDistrictStatisticsQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ReturnsStatisticsFromService()
        {
            var serviceMock = new Mock<IPolicyReadService>();
            var loggerMock = new Mock<ILogger<GetDistrictStatisticsQueryHandler>>();
            var expectedStats = new List<LocationStatisticDto> { new LocationStatisticDto("Kathmandu", 5, 50000m) };
            
            serviceMock.Setup(s => s.GetStatisticsByDistrictAsync(It.IsAny<CancellationToken>())).ReturnsAsync(expectedStats);

            var handler = new GetDistrictStatisticsQueryHandler(serviceMock.Object, loggerMock.Object);
            var result = await handler.Handle(new GetDistrictStatisticsQuery(), CancellationToken.None);

            result.Should().BeEquivalentTo(expectedStats);
        }
    }
}