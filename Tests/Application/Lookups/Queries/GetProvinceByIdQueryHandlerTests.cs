using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Queries.GetProvinceById;
using Domain.Entities.Lookups;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetProvinceByIdQueryHandlerTests
    {
        [Fact]
        public async Task Handle_EntityExists_ReturnsDto()
        {
            var repoMock = new Mock<IProvinceRepository>();
            var id = Guid.NewGuid();
            repoMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(new Province(id, "Bagmati", Guid.NewGuid()));

            var handler = new GetProvinceByIdQueryHandler(repoMock.Object);
            var result = await handler.Handle(new GetProvinceByIdQuery(id), CancellationToken.None);

            result.Should().NotBeNull();
            result!.Name.Should().Be("Bagmati");
        }
    }
}