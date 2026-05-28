using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Queries.GetAllDistricts;
using Domain.Entities.Lookups;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetAllDistrictsQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ReturnsMappedLocationDtos()
        {
            var repoMock = new Mock<IDistrictRepository>();
            var entities = new List<District> { new District(Guid.NewGuid(), Guid.NewGuid(), "KTM", Guid.NewGuid()) };
            repoMock.Setup(r => r.GetAllAsync(null, null, It.IsAny<CancellationToken>())).ReturnsAsync(entities);

            var handler = new GetAllDistrictsQueryHandler(repoMock.Object);
            var result = await handler.Handle(new GetAllDistrictsQuery(), CancellationToken.None);

            result.Should().HaveCount(1);
            result.First().Name.Should().Be("KTM");
            result.First().ParentId.Should().Be(entities[0].ProvinceId);
        }
    }
}