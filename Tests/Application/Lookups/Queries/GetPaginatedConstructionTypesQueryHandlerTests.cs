using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Application.DTOs;
using Application.Features.Lookups.Queries.GetPaginatedConstructionTypes;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetPaginatedConstructionTypesQueryHandlerTests
    {
        [Fact]
        public async Task Handle_WithSearchTerm_ReturnsFilteredAndPaginatedResult()
        {
            var cacheMock = new Mock<ICacheService>();
            var repoMock = new Mock<IConstructionTypeRepository>();
            var cachedData = new List<LookupItemDto> 
            { 
                new LookupItemDto(Guid.NewGuid(), "RCC"), 
                new LookupItemDto(Guid.NewGuid(), "Steel Frame") 
            };

            cacheMock.Setup(c => c.GetOrSetAsync(It.IsAny<string>(), It.IsAny<Func<CancellationToken, Task<List<LookupItemDto>>>>(), It.IsAny<TimeSpan?>(), It.IsAny<IEnumerable<string>?>(), It.IsAny<CancellationToken>()))
                     .ReturnsAsync(cachedData);

            var handler = new GetPaginatedConstructionTypesQueryHandler(repoMock.Object, cacheMock.Object);
            var result = await handler.Handle(new GetPaginatedConstructionTypesQuery(1, 10, "Ste"), CancellationToken.None);

            result.TotalCount.Should().Be(1);
            result.Items.First().Name.Should().Be("Steel Frame");
        }
    }
}