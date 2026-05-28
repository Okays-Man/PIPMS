using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Application.DTOs;
using Application.Features.Lookups.Queries.GetPaginatedProvinces;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetPaginatedProvincesQueryHandlerTests
    {
        [Fact]
        public async Task Handle_WithSearchTerm_ReturnsFilteredAndPaginatedResult()
        {
            var cacheMock = new Mock<ICacheService>();
            var repoMock = new Mock<IProvinceRepository>();
            var cachedData = new List<LookupItemDto> 
            { 
                new LookupItemDto(Guid.NewGuid(), "Bagmati"), 
                new LookupItemDto(Guid.NewGuid(), "Gandaki") 
            };

            cacheMock.Setup(c => c.GetOrSetAsync(It.IsAny<string>(), It.IsAny<Func<CancellationToken, Task<List<LookupItemDto>>>>(), It.IsAny<TimeSpan?>(), It.IsAny<IEnumerable<string>?>(), It.IsAny<CancellationToken>()))
                     .ReturnsAsync(cachedData);

            var handler = new GetPaginatedProvincesQueryHandler(repoMock.Object, cacheMock.Object);
            var result = await handler.Handle(new GetPaginatedProvincesQuery(1, 10, "Bag"), CancellationToken.None);

            result.TotalCount.Should().Be(1);
            result.Items.First().Name.Should().Be("Bagmati");
        }
    }
}