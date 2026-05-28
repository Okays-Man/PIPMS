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
    public class GetProvinceStatisticsQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ReturnsStatisticsFromService()
        {
            var serviceMock = new Mock<IPolicyReadService>();
            var loggerMock = new Mock<ILogger<GetProvinceStatisticsQueryHandler>>();
            var expectedStats = new List<LocationStatisticDto> { new LocationStatisticDto("Bagmati", 10, 100000m) };
            
            serviceMock.Setup(s => s.GetStatisticsByProvinceAsync(It.IsAny<CancellationToken>())).ReturnsAsync(expectedStats);

            var handler = new GetProvinceStatisticsQueryHandler(serviceMock.Object, loggerMock.Object);
            var result = await handler.Handle(new GetProvinceStatisticsQuery(), CancellationToken.None);

            result.Should().BeEquivalentTo(expectedStats);
        }
    }
}
