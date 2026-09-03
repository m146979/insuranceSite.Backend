
using InsuranceSite.BackEnd.Common.Messages;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Serilog;

using System.Collections;


namespace InsuranceSite.BackEnd.Infrastructure.Services.Caching
{
    /// <summary>
    /// An in-memory implementation of the ICacheService for caching application data.
    /// </summary>
    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _cache;
        private static readonly TimeSpan DefaultSlidingExpiration = TimeSpan.FromMinutes(30);

        public MemoryCacheService(IMemoryCache cache)
        {
            ArgumentNullException.ThrowIfNull(cache);
            _cache = cache;
        }

        public Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? absoluteExpiration = null)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException(
                    CommonMessages.CacheKeyCannotBeNullOrEmpty,
                    nameof(key)
                );
            ArgumentNullException.ThrowIfNull(factory);

            return GetOrSetCoreAsync(key, factory, absoluteExpiration);
        }

        private async Task<T> GetOrSetCoreAsync<T>(string key, Func<Task<T>> factory, TimeSpan? absoluteExpiration)
        {
            try
            {
                // When absoluteExpiration <= TimeSpan.Zero, don't cache—just invoke the factory and remove any cache.
                if (absoluteExpiration.HasValue && absoluteExpiration.Value <= TimeSpan.Zero)
                {
                    Log.Debug("Zero or negative expiration for key '{Key}', removing from cache and bypassing cache.", key);
                    _cache.Remove(key);
                    return await factory().ConfigureAwait(false);
                }

                // Get or create the cache entry asynchronously.
                var cached = await _cache.GetOrCreateAsync(key, async cacheEntry =>
                {
                    Log.Debug("Cache miss for key '{Key}'. Value will be generated.", key);

                    if (absoluteExpiration.HasValue)
                        cacheEntry.SetAbsoluteExpiration(absoluteExpiration.Value);
                    else
                        cacheEntry.SetSlidingExpiration(DefaultSlidingExpiration);

                    cacheEntry.SetPriority(CacheItemPriority.Normal);
                    cacheEntry.RegisterPostEvictionCallback((evictedKey, value, reason, state) =>
                    {
                        Log.Debug("Cache entry '{Key}' was evicted. Reason: {Reason}.", evictedKey, reason);
                    });

                    var value = await factory().ConfigureAwait(false);
                    cacheEntry.SetSize(EstimateCacheEntrySize(value));
                    return value;
                }).ConfigureAwait(false);
                return cached!;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred in GetOrSetAsync for key '{Key}'. Returning factory value.", key);
                return await factory().ConfigureAwait(false);
            }
        }

        public Task<T> GetAsync<T>(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException(
                    CommonMessages.CacheKeyCannotBeNullOrEmpty,
                    nameof(key)
                );
            try
            {
                var result = _cache.TryGetValue(key, out var obj) ? (T)obj! : default;
                Log.Debug("GetAsync for key '{Key}': {Found}.", key, result is not null);
                return Task.FromResult<T>(result!);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred in GetAsync for key '{Key}'.", key);
                return Task.FromResult<T>(default!);
            }
        }

        public void Remove(string key)
        {
            if (!string.IsNullOrWhiteSpace(key))
            {
                Log.Debug("Removing cache entry for key: '{Key}'.", key);
                _cache.Remove(key);
            }
        }

        private static long EstimateCacheEntrySize<T>(T value)
        {
            if (value is null)
                return 1;

            if (value is ICollection collection)
                return Math.Clamp(collection.Count, 1, 256);

            if (value is string text)
                return Math.Clamp(text.Length / 128, 1, 64);

            return 1;
        }
    }
}
