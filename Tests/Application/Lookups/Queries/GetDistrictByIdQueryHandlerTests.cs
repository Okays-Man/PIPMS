using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Queries.GetDistrictById;
using Domain.Entities.Lookups;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetDistrictByIdQueryHandlerTests
    {
        [Fact]
        public async Task Handle_EntityExists_ReturnsDto()
        {
            var repoMock = new Mock<IDistrictRepository>();
            var id = Guid.NewGuid();
            repoMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(new District(id, Guid.NewGuid(), "KTM", Guid.NewGuid()));

            var handler = new GetDistrictByIdQueryHandler(repoMock.Object);
            var result = await handler.Handle(new GetDistrictByIdQuery(id), CancellationToken.None);

            result.Should().NotBeNull();
            result!.Name.Should().Be("KTM");
        }
    }
}