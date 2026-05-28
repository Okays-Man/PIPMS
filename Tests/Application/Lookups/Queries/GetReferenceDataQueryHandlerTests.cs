using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Features.Lookups.Queries.GetReferenceData;
using FluentAssertions;
using Moq;
using Xunit;

namespace Tests.Application.Lookups.Queries
{
    public class GetReferenceDataQueryHandlerTests
    {
        [Fact]
        public async Task Handle_ReturnsReferenceData()
        {
            var mockService = new Mock<IReferenceDataQueryService>();
            var expectedDto = new ReferenceDataDto(
                new List<LookupItemDto>(), new List<LocationLookupItemDto>(), new List<LocationLookupItemDto>(),
                new List<LookupItemDto>(), new List<LookupItemDto>(), new List<LookupItemDto>()
            );
            mockService.Setup(s => s.GetReferenceDataAsync(It.IsAny<CancellationToken>())).ReturnsAsync(expectedDto);

            var handler = new GetReferenceDataQueryHandler(mockService.Object);
            var result = await handler.Handle(new GetReferenceDataQuery(), CancellationToken.None);

            result.Should().Be(expectedDto);
        }
    }
}
