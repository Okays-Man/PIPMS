using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Queries.GetAllRiskTypes;
using Domain.Entities.Lookups;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetAllRiskTypesQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ReturnsMappedDtos()
        {
            var repoMock = new Mock<IRiskTypeRepository>();
            var entities = new List<RiskType> { new RiskType(Guid.NewGuid(), "High", Guid.NewGuid()) };
            repoMock.Setup(r => r.GetAllAsync(null, It.IsAny<CancellationToken>())).ReturnsAsync(entities);

            var handler = new GetAllRiskTypesQueryHandler(repoMock.Object);
            var result = await handler.Handle(new GetAllRiskTypesQuery(), CancellationToken.None);

            result.Should().HaveCount(1);
            result.First().Name.Should().Be("High");
        }
    }
}