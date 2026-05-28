using System.Collections.Generic;
using System.Linq;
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
    public class CacheInvalidationBehaviorTests
    {
        private readonly Mock<ICacheService> _cacheServiceMock = new();
        private readonly CacheInvalidationBehavior<TestRequest, TestResponse> _behavior;

        public CacheInvalidationBehaviorTests()
        {
            _behavior = new CacheInvalidationBehavior<TestRequest, TestResponse>(_cacheServiceMock.Object);
        }

        [Fact]
        public async Task Handle_RequestNotInvalidator_CallsNextAndDoesNotInvalidate()
        {
            var request = new TestRequest();
            var response = new TestResponse();
            RequestHandlerDelegate<TestResponse> next = () => Task.FromResult(response);

            var result = await _behavior.Handle(request, next, CancellationToken.None);

            result.Should().Be(response);
            _cacheServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_RequestIsInvalidator_CallsNextAndRemovesByTags()
        {
            var request = new TestInvalidatorRequest();
            var response = new TestResponse();
            RequestHandlerDelegate<TestResponse> next = () => Task.FromResult(response);

            var result = await _behavior.Handle(request, next, CancellationToken.None);

            result.Should().Be(response);
            _cacheServiceMock.Verify(c => c.RemoveMultipleAsync(
                It.Is<IEnumerable<string>>(keys => !keys.Any()),
                request.InvalidateTags,
                It.IsAny<CancellationToken>()), Times.Once);
        }

        public class TestRequest : IRequest<TestResponse> { }
        public class TestInvalidatorRequest : TestRequest, ICacheInvalidator
        {
            public IEnumerable<string> InvalidateTags => new[] { "tag_to_clear" };
        }
        public class TestResponse { }
    }
}