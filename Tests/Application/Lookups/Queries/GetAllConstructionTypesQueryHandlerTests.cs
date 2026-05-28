using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Queries.GetAllConstructionTypes;
using Domain.Entities.Lookups;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetAllConstructionTypesQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ReturnsMappedDtos()
        {
            var repoMock = new Mock<IConstructionTypeRepository>();
            var entities = new List<ConstructionType> { new ConstructionType(Guid.NewGuid(), "RCC", Guid.NewGuid()) };
            repoMock.Setup(r => r.GetAllAsync(null, It.IsAny<CancellationToken>())).ReturnsAsync(entities);

            var handler = new GetAllConstructionTypesQueryHandler(repoMock.Object);
            var result = await handler.Handle(new GetAllConstructionTypesQuery(), CancellationToken.None);

            result.Should().HaveCount(1);
            result.First().Name.Should().Be("RCC");
        }
    }
}