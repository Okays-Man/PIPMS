using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Application.DTOs;
using Application.Features.Lookups.Queries.GetPaginatedDistricts;
using Domain.Entities.Lookups;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetPaginatedDistrictsQueryHandlerTests
    {
        private readonly Mock<IDistrictRepository> _repositoryMock = new();
        private readonly Mock<ICacheService> _cacheServiceMock = new();
        private readonly GetPaginatedDistrictsQueryHandler _handler;

        public GetPaginatedDistrictsQueryHandlerTests()
        {
            _handler = new GetPaginatedDistrictsQueryHandler(_repositoryMock.Object, _cacheServiceMock.Object);
        }

        [Fact]
        public async Task Handle_LoadsFromCacheOrDatabase_FiltersAndReturnsPaginatedResult()
        {
            var provinceId = Guid.NewGuid();
            var query = new GetPaginatedDistrictsQuery(1, 2, "ra", provinceId);

            var cachedItems = new List<District>
            {
                new District(Guid.NewGuid(), provinceId, "Morang", Guid.NewGuid()),
                new District(Guid.NewGuid(), provinceId, "Dharan", Guid.NewGuid()),
                new District(Guid.NewGuid(), provinceId, "Ilam", Guid.NewGuid())
            };

            _cacheServiceMock.Setup(c => c.GetOrSetAsync(
                It.IsAny<string>(),
                It.IsAny<Func<CancellationToken, Task<List<LocationLookupItemDto>>>>(),
                It.IsAny<TimeSpan?>(),
                It.IsAny<IEnumerable<string>?>(),
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(cachedItems.Select(x => new LocationLookupItemDto(x.Id, x.ProvinceId, x.Name)).ToList());

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Should().NotBeNull();
            result.PageNumber.Should().Be(1);
            result.PageSize.Should().Be(2);
            result.TotalCount.Should().Be(2);
            result.Items.Should().HaveCount(2);
            result.Items.Any(x => x.Name == "Morang").Should().BeTrue();
            result.Items.Any(x => x.Name == "Dharan").Should().BeTrue();
        }
    }
}