using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Application.Common.Caching.Behaviors;
using FluentAssertions;
using MediatR;
using Moq;
using Xunit;

namespace Tests.Application.Common.Caching.Behaviors
{
    public class CachingBehaviorTests
    {
        private readonly Mock<ICacheService> _cacheServiceMock = new();
        private readonly CachingBehavior<TestRequest, TestResponse> _behavior;

        public CachingBehaviorTests()
        {
            _behavior = new CachingBehavior<TestRequest, TestResponse>(_cacheServiceMock.Object);
        }

        [Fact]
        public async Task Handle_RequestNotCacheable_CallsNextImmediately()
        {
            var request = new TestRequest();
            var response = new TestResponse();
            RequestHandlerDelegate<TestResponse> next = () => Task.FromResult(response);

            var result = await _behavior.Handle(request, next, CancellationToken.None);

            result.Should().Be(response);
            _cacheServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_RequestIsCacheable_UsesGetOrSetAsync()
        {
            var request = new TestCacheableRequest();
            var response = new TestResponse();
            RequestHandlerDelegate<TestResponse> next = () => Task.FromResult(response);

            _cacheServiceMock.Setup(c => c.GetOrSetAsync(
                request.CacheKey,
                It.IsAny<Func<CancellationToken, Task<TestResponse>>>(),
                request.Expiration,
                request.Tags,
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _behavior.Handle(request, next, CancellationToken.None);

            result.Should().Be(response);
            _cacheServiceMock.Verify(c => c.GetOrSetAsync(
                request.CacheKey,
                It.IsAny<Func<CancellationToken, Task<TestResponse>>>(),
                request.Expiration,
                request.Tags,
                It.IsAny<CancellationToken>()), Times.Once);
        }

        public class TestRequest : IRequest<TestResponse> { }
        public class TestCacheableRequest : TestRequest, ICacheable
        {
            public string CacheKey => "test_key";
            public TimeSpan? Expiration => TimeSpan.FromMinutes(5);
            public IEnumerable<string>? Tags => new[] { "test_tag" };
        }
        public class TestResponse { }
    }
}