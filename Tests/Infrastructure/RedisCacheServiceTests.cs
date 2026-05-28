using Infrastructure.Caching;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Xunit;
using FluentAssertions;

namespace Tests.Infrastructure
{
    public class RedisCacheServiceTests
    {
        private readonly Mock<IDistributedCache> _distributedCacheMock = new();
        private readonly Mock<ILogger<RedisCacheService>> _loggerMock = new();
        private readonly RedisCacheService _cacheService;

        public RedisCacheServiceTests()
        {
            _cacheService = new RedisCacheService(_distributedCacheMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task TryGetAsync_WhenCacheHit_ReturnsDeserializedObject()
        {
            string key = "test_key";
            var expectedValue = new TestObj { Name = "Test" };
            string jsonString = JsonSerializer.Serialize(expectedValue);
            byte[] encodedBytes = Encoding.UTF8.GetBytes(jsonString);

            _distributedCacheMock.Setup(c => c.GetAsync(key, It.IsAny<CancellationToken>()))
                                 .ReturnsAsync(encodedBytes);

            var (found, result) = await _cacheService.TryGetAsync<TestObj>(key);

            found.Should().BeTrue();
            result!.Name.Should().Be("Test");
        }

        [Fact]
        public async Task SetAsync_SetsInCacheWithoutTagRevisions()
        {
            string key = "base_key";
            var value = new TestObj { Name = "Data" };
            
            await _cacheService.SetAsync(key, value, TimeSpan.FromMinutes(10), new[] { "tag1" });

            _distributedCacheMock.Verify(c => c.SetAsync(
                "base_key", 
                It.IsAny<byte[]>(), 
                It.Is<DistributedCacheEntryOptions>(o => o.AbsoluteExpirationRelativeToNow == TimeSpan.FromMinutes(10)), 
                It.IsAny<CancellationToken>()), Times.Once);
        }

        private class TestObj { public string Name { get; set; } = string.Empty; }
    }
}