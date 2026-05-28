using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Queries.GetAllPropertyTypes;
using Domain.Entities.Lookups;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetAllPropertyTypesQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ReturnsMappedDtos()
        {
            var repoMock = new Mock<IPropertyTypeRepository>();
            var entities = new List<PropertyType> { new PropertyType(Guid.NewGuid(), "Res", Guid.NewGuid()) };
            repoMock.Setup(r => r.GetAllAsync(null, It.IsAny<CancellationToken>())).ReturnsAsync(entities);

            var handler = new GetAllPropertyTypesQueryHandler(repoMock.Object);
            var result = await handler.Handle(new GetAllPropertyTypesQuery(), CancellationToken.None);

            result.Should().HaveCount(1);
            result.First().Name.Should().Be("Res");
        }
    }
}