using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Queries.GetPropertyTypeById;
using Domain.Entities.Lookups;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetPropertyTypeByIdQueryHandlerTests
    {
        [Fact]
        public async Task Handle_EntityExists_ReturnsDto()
        {
            var repoMock = new Mock<IPropertyTypeRepository>();
            var id = Guid.NewGuid();
            repoMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(new PropertyType(id, "Res", Guid.NewGuid()));

            var handler = new GetPropertyTypeByIdQueryHandler(repoMock.Object);
            var result = await handler.Handle(new GetPropertyTypeByIdQuery(id), CancellationToken.None);

            result.Should().NotBeNull();
            result!.Name.Should().Be("Res");
        }
    }
}