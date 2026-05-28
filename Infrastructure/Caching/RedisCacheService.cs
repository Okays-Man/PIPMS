using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Caching;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Infrastructure.Caching
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _cache;
        private readonly Lazy<IConnectionMultiplexer>? _redisLazy;
        private readonly ILogger<RedisCacheService> _logger;

        private const int LockStripes = 1024;
        private static readonly SemaphoreSlim[] _lockPool = Enumerable
            .Range(0, LockStripes)
            .Select(_ => new SemaphoreSlim(1, 1))
            .ToArray();

        private static readonly JsonSerializerOptions _options = new()
        {
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip,
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };

        public RedisCacheService(IDistributedCache cache, ILogger<RedisCacheService> logger, Lazy<IConnectionMultiplexer>? redisLazy = null)
        {
            _cache = cache;
            _logger = logger;
            _redisLazy = redisLazy;
        }

        private IConnectionMultiplexer? Redis => _redisLazy?.Value;

        private static SemaphoreSlim GetLockByKey(string key)
        {
            unchecked
            {
                uint hash = 2166136261;
                foreach (char c in key)
                {
                    hash = (hash ^ c) * 16777619;
                }
                return _lockPool[hash % LockStripes];
            }
        }

        public async Task<(bool Found, T? Value)> TryGetAsync<T>(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                var data = await _cache.GetStringAsync(key, cancellationToken);
                if (data == null) return (false, default);
                return (true, JsonSerializer.Deserialize<T>(data, _options));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache Get failure. Bypassing.");
                return (false, default);
            }
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expirationTime = null, IEnumerable<string>? tags = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var options = new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = expirationTime ?? TimeSpan.FromHours(2) };
                await _cache.SetStringAsync(key, JsonSerializer.Serialize(value, _options), options, cancellationToken);

                var redis = Redis;
                if (redis != null && redis.IsConnected && tags != null && tags.Any())
                {
                    var db = redis.GetDatabase();
                    var score = DateTimeOffset.UtcNow.Add(expirationTime ?? TimeSpan.FromHours(2)).ToUnixTimeSeconds();

                    foreach (var tag in tags)
                    {
                        var tagKey = $"{CacheKeys.Prefix}tag_zset_{tag}";
                        try
                        {
                            await db.SortedSetAddAsync(tagKey, key, score);
                            await db.SortedSetRemoveRangeByScoreAsync(tagKey, 0, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
                        }
                        catch (RedisServerException ex) when (ex.Message.Contains("WRONGTYPE"))
                        {
                            _logger.LogWarning(ex, "Corrupted tag key {TagKey} found. Deleting and recreating.", tagKey);
                            await db.KeyDeleteAsync(tagKey);
                            await db.SortedSetAddAsync(tagKey, key, score);
                            await db.SortedSetRemoveRangeByScoreAsync(tagKey, 0, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "Failed to update tag {TagKey} for cache key {CacheKey}.", tagKey, key);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache Set failure. Bypassing.");
            }
        }

        public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        {
            try { await _cache.RemoveAsync(key, cancellationToken); }
            catch (Exception ex) { _logger.LogWarning(ex, "Cache Remove failure."); }
        }

        public async Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
        {
            await RemoveMultipleAsync(Enumerable.Empty<string>(), new[] { prefix }, cancellationToken);
        }

        public async Task RemoveMultipleAsync(IEnumerable<string> keys, IEnumerable<string> tags, CancellationToken cancellationToken = default)
        {
            try
            {
                if (keys != null)
                {
                    foreach (var key in keys) await _cache.RemoveAsync(key, cancellationToken);
                }

                var redis = Redis;
                if (redis != null && redis.IsConnected && tags != null && tags.Any())
                {
                    var db = redis.GetDatabase();
                    foreach (var tag in tags)
                    {
                        var tagKey = $"{CacheKeys.Prefix}tag_zset_{tag}";
                        try
                        {
                            var taggedKeys = await db.SortedSetRangeByScoreAsync(tagKey);

                            foreach (var tk in taggedKeys)
                            {
                                await _cache.RemoveAsync(tk.ToString(), cancellationToken);
                            }
                            await db.KeyDeleteAsync(tagKey);
                        }
                        catch (RedisServerException ex) when (ex.Message.Contains("WRONGTYPE"))
                        {
                            _logger.LogWarning(ex, "Corrupted tag key {TagKey} found during invalidation. Deleting.", tagKey);
                            await db.KeyDeleteAsync(tagKey);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "Failed to invalidate cache for tag {TagKey}.", tagKey);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache RemoveMultiple failure.");
            }
        }

        public async Task<T> GetOrSetAsync<T>(string key, Func<CancellationToken, Task<T>> factory, TimeSpan? expirationTime = null, IEnumerable<string>? tags = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var (found, cached) = await TryGetAsync<T>(key, cancellationToken);
                if (found) return cached!;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache read failure in GetOrSetAsync. Bypassing.");
            }

            var keyLock = GetLockByKey(key);
            await keyLock.WaitAsync(cancellationToken);

            try
            {
                var (foundAgain, cachedAgain) = await TryGetAsync<T>(key, cancellationToken);
                if (foundAgain) return cachedAgain!;

                var result = await factory(cancellationToken);

                if (result != null)
                {
                    await SetAsync(key, result, expirationTime, tags, cancellationToken);
                }

                return result;
            }
            finally
            {
                keyLock.Release();
            }
        }

        public async Task ClearAllAsync(CancellationToken cancellationToken = default)
        {
            var redis = Redis;
            if (redis == null || !redis.IsConnected)
            {
                throw new InvalidOperationException("Cannot clear cache. Redis is not connected or configured.");
            }

            try
            {
                var endpoints = redis.GetEndPoints();
                var db = redis.GetDatabase();

                foreach (var endpoint in endpoints)
                {
                    var server = redis.GetServer(endpoint);
                    if (server.IsReplica) continue;

                    await foreach (var key in server.KeysAsync(pattern: CacheKeys.Prefix + "*").WithCancellation(cancellationToken))
                    {
                        await db.KeyDeleteAsync(key, CommandFlags.FireAndForget);
                    }
                }
            }
            catch (RedisException ex)
            {
                _logger.LogError(ex, "Redis connection failure during ClearAll operation.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected failure during ClearAll operation.");
                throw;
            }
        }
    }
}