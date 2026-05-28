using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Queries.GetMunicipalityById;
using Domain.Entities.Lookups;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetMunicipalityByIdQueryHandlerTests
    {
        [Fact]
        public async Task Handle_EntityExists_ReturnsDto()
        {
            var repoMock = new Mock<IMunicipalityRepository>();
            var id = Guid.NewGuid();
            repoMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(new Municipality(id, Guid.NewGuid(), "Metro", Guid.NewGuid()));

            var handler = new GetMunicipalityByIdQueryHandler(repoMock.Object);
            var result = await handler.Handle(new GetMunicipalityByIdQuery(id), CancellationToken.None);

            result.Should().NotBeNull();
            result!.Name.Should().Be("Metro");
        }
    }
}