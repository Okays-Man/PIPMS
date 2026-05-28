using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Queries.GetAllProvinces;
using Domain.Entities.Lookups;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetAllProvincesQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ReturnsMappedDtos()
        {
            var repoMock = new Mock<IProvinceRepository>();
            var entities = new List<Province> { new Province(Guid.NewGuid(), "Bagmati", Guid.NewGuid()) };
            repoMock.Setup(r => r.GetAllAsync(null, It.IsAny<CancellationToken>())).ReturnsAsync(entities);

            var handler = new GetAllProvincesQueryHandler(repoMock.Object);
            var result = await handler.Handle(new GetAllProvincesQuery(), CancellationToken.None);

            result.Should().HaveCount(1);
            result.First().Name.Should().Be("Bagmati");
        }
    }
}