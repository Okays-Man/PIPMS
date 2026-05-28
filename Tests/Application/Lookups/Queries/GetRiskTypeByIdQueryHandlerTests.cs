using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Queries.GetRiskTypeById;
using Domain.Entities.Lookups;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetRiskTypeByIdQueryHandlerTests
    {
        [Fact]
        public async Task Handle_EntityExists_ReturnsDto()
        {
            var repoMock = new Mock<IRiskTypeRepository>();
            var id = Guid.NewGuid();
            repoMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(new RiskType(id, "High", Guid.NewGuid()));

            var handler = new GetRiskTypeByIdQueryHandler(repoMock.Object);
            var result = await handler.Handle(new GetRiskTypeByIdQuery(id), CancellationToken.None);

            result.Should().NotBeNull();
            result!.Name.Should().Be("High");
        }
    }
}