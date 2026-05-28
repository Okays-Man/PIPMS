using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Application.DTOs;
using Application.Features.Lookups.Queries.GetPaginatedMunicipalities;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetPaginatedMunicipalitiesQueryHandlerTests
    {
        [Fact]
        public async Task Handle_WithSearchTerm_ReturnsFilteredAndPaginatedResult()
        {
            var cacheMock = new Mock<ICacheService>();
            var repoMock = new Mock<IMunicipalityRepository>();
            var cachedData = new List<LocationLookupItemDto> 
            { 
                new LocationLookupItemDto(Guid.NewGuid(), Guid.NewGuid(), "KTM Metro"), 
                new LocationLookupItemDto(Guid.NewGuid(), Guid.NewGuid(), "Lalitpur Metro") 
            };

            cacheMock.Setup(c => c.GetOrSetAsync(It.IsAny<string>(), It.IsAny<Func<CancellationToken, Task<List<LocationLookupItemDto>>>>(), It.IsAny<TimeSpan?>(), It.IsAny<IEnumerable<string>?>(), It.IsAny<CancellationToken>()))
                     .ReturnsAsync(cachedData);

            var handler = new GetPaginatedMunicipalitiesQueryHandler(repoMock.Object, cacheMock.Object);
            var result = await handler.Handle(new GetPaginatedMunicipalitiesQuery(1, 10, "Lalit"), CancellationToken.None);

            result.TotalCount.Should().Be(1);
            result.Items.First().Name.Should().Be("Lalitpur Metro");
        }
    }
}