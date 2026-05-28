using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Application.DTOs;
using Application.Features.Lookups.Queries.GetPaginatedPropertyTypes;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetPaginatedPropertyTypesQueryHandlerTests
    {
        [Fact]
        public async Task Handle_WithSearchTerm_ReturnsFilteredAndPaginatedResult()
        {
            var cacheMock = new Mock<ICacheService>();
            var repoMock = new Mock<IPropertyTypeRepository>();
            var cachedData = new List<LookupItemDto> 
            { 
                new LookupItemDto(Guid.NewGuid(), "Residential"), 
                new LookupItemDto(Guid.NewGuid(), "Commercial") 
            };

            cacheMock.Setup(c => c.GetOrSetAsync(It.IsAny<string>(), It.IsAny<Func<CancellationToken, Task<List<LookupItemDto>>>>(), It.IsAny<TimeSpan?>(), It.IsAny<IEnumerable<string>?>(), It.IsAny<CancellationToken>()))
                     .ReturnsAsync(cachedData);

            var handler = new GetPaginatedPropertyTypesQueryHandler(repoMock.Object, cacheMock.Object);
            var result = await handler.Handle(new GetPaginatedPropertyTypesQuery(1, 10, "Comm"), CancellationToken.None);

            result.TotalCount.Should().Be(1);
            result.Items.First().Name.Should().Be("Commercial");
        }
    }
}