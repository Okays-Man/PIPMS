using Application.Common.Caching;
using Application.DTOs;
using Application.Features.Policies.Queries.GetPaginatedPolicies;
using Moq;
using FluentAssertions;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using System;

namespace Tests.Application.Policies.Queries
{
    public class GetPaginatedPoliciesQueryHandlerTests
    {
        private readonly Mock<IPolicyReadService> _readServiceMock = new();
        private readonly Mock<ICacheService> _cacheServiceMock = new();
        private readonly Mock<Microsoft.Extensions.Logging.ILogger<GetPaginatedPoliciesQueryHandler>> _loggerMock = new();
        private readonly GetPaginatedPoliciesQueryHandler _handler;

        public GetPaginatedPoliciesQueryHandlerTests()
        {
            _handler = new GetPaginatedPoliciesQueryHandler(_readServiceMock.Object, _cacheServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_WithSearchTerm_BypassesCacheAndCallsReadService()
        {
            var query = new GetPaginatedPoliciesQuery(1, 10, "John", null, null, null, null);
            var expectedResult = new PaginatedResult<PolicySummaryDto>(new List<PolicySummaryDto>(), 0, 1, 10, null);
            
            _readServiceMock.Setup(s => s.GetPaginatedPolicySummariesAsync(1, 10, "John", null, null, null, null, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(expectedResult);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Should().Be(expectedResult);
            _cacheServiceMock.Verify(c => c.GetOrSetAsync(It.IsAny<string>(), It.IsAny<Func<CancellationToken, Task<PaginatedResult<PolicySummaryDto>>>>(), It.IsAny<TimeSpan?>(), It.IsAny<IEnumerable<string>?>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_WithoutSearchTerm_UsesCacheService()
        {
            var query = new GetPaginatedPoliciesQuery(1, 10, null, null, null, null, null);
            var expectedResult = new PaginatedResult<PolicySummaryDto>(new List<PolicySummaryDto>(), 0, 1, 10, null);

            _cacheServiceMock.Setup(c => c.GetOrSetAsync(It.IsAny<string>(), It.IsAny<Func<CancellationToken, Task<PaginatedResult<PolicySummaryDto>>>>(), It.IsAny<TimeSpan?>(), It.IsAny<IEnumerable<string>?>(), It.IsAny<CancellationToken>()))
                             .ReturnsAsync(expectedResult);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Should().Be(expectedResult);
            _cacheServiceMock.Verify(c => c.GetOrSetAsync(It.IsAny<string>(), It.IsAny<Func<CancellationToken, Task<PaginatedResult<PolicySummaryDto>>>>(), It.IsAny<TimeSpan?>(), It.IsAny<IEnumerable<string>?>(), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}