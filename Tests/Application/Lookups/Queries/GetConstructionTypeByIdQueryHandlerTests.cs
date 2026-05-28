using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Queries.GetConstructionTypeById;
using Domain.Entities.Lookups;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetConstructionTypeByIdQueryHandlerTests
    {
        [Fact]
        public async Task Handle_EntityExists_ReturnsDto()
        {
            var repoMock = new Mock<IConstructionTypeRepository>();
            var id = Guid.NewGuid();
            repoMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(new ConstructionType(id, "RCC", Guid.NewGuid()));

            var handler = new GetConstructionTypeByIdQueryHandler(repoMock.Object);
            var result = await handler.Handle(new GetConstructionTypeByIdQuery(id), CancellationToken.None);

            result.Should().NotBeNull();
            result!.Name.Should().Be("RCC");
        }
    }
}