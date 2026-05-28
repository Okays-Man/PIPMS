using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Application.DTOs;
using Application.Features.Lookups.Queries.GetPaginatedRiskTypes;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetPaginatedRiskTypesQueryHandlerTests
    {
        [Fact]
        public async Task Handle_WithSearchTerm_ReturnsFilteredAndPaginatedResult()
        {
            var cacheMock = new Mock<ICacheService>();
            var repoMock = new Mock<IRiskTypeRepository>();
            var cachedData = new List<LookupItemDto> 
            { 
                new LookupItemDto(Guid.NewGuid(), "High"), 
                new LookupItemDto(Guid.NewGuid(), "Low") 
            };

            cacheMock.Setup(c => c.GetOrSetAsync(It.IsAny<string>(), It.IsAny<Func<CancellationToken, Task<List<LookupItemDto>>>>(), It.IsAny<TimeSpan?>(), It.IsAny<IEnumerable<string>?>(), It.IsAny<CancellationToken>()))
                     .ReturnsAsync(cachedData);

            var handler = new GetPaginatedRiskTypesQueryHandler(repoMock.Object, cacheMock.Object);
            var result = await handler.Handle(new GetPaginatedRiskTypesQuery(1, 10, "High"), CancellationToken.None);

            result.TotalCount.Should().Be(1);
            result.Items.First().Name.Should().Be("High");
        }
    }
}
