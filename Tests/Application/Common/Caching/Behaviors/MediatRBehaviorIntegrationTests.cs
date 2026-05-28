using Application;
using Application.Common.Caching;
using Application.DTOs;
using Application.Features.Lookups.Queries.GetReferenceData;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Tests.Application.Common.Caching.Behaviors
{
    public class MediatRBehaviorIntegrationTests
    {
        [Fact]
        public async Task MediatR_Pipeline_InvokesCachingBehavior()
        {
            var services = new ServiceCollection();
            services.AddApplication();

            var cacheMock = new Mock<ICacheService>();
            cacheMock.Setup(c => c.GetOrSetAsync(It.IsAny<string>(), It.IsAny<Func<CancellationToken, Task<ReferenceDataDto>>>(), It.IsAny<TimeSpan?>(), It.IsAny<IEnumerable<string>?>(), It.IsAny<CancellationToken>()))
                     .ReturnsAsync(new ReferenceDataDto(new List<LookupItemDto>(), new List<LocationLookupItemDto>(), new List<LocationLookupItemDto>(), new List<LookupItemDto>(), new List<LookupItemDto>(), new List<LookupItemDto>()));

            services.AddSingleton(cacheMock.Object);
            services.AddTransient<IReferenceDataQueryService>(sp => new Mock<IReferenceDataQueryService>().Object);

            var provider = services.BuildServiceProvider();
            var mediator = provider.GetRequiredService<IMediator>();

            await mediator.Send(new GetReferenceDataQuery());

            cacheMock.Verify(c => c.GetOrSetAsync(
                CacheKeys.ReferenceData,
                It.IsAny<Func<CancellationToken, Task<ReferenceDataDto>>>(),
                It.IsAny<TimeSpan?>(),
                It.IsAny<IEnumerable<string>?>(),
                It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}