using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Lookups.Queries.GetAllMunicipalities;
using Domain.Entities.Lookups;
using Domain.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetAllMunicipalitiesQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ReturnsMappedLocationDtos()
        {
            var repoMock = new Mock<IMunicipalityRepository>();
            var entities = new List<Municipality> { new Municipality(Guid.NewGuid(), Guid.NewGuid(), "Metro", Guid.NewGuid()) };
            repoMock.Setup(r => r.GetAllAsync(null, null, It.IsAny<CancellationToken>())).ReturnsAsync(entities);

            var handler = new GetAllMunicipalitiesQueryHandler(repoMock.Object);
            var result = await handler.Handle(new GetAllMunicipalitiesQuery(), CancellationToken.None);

            result.Should().HaveCount(1);
            result.First().Name.Should().Be("Metro");
        }
    }
}