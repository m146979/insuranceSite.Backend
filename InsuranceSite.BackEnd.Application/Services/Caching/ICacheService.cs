


namespace InsuranceSite.BackEnd.Application.Services.Caching
{
    /// <summary>
    /// Provides methods for caching data in-memory.
    /// </summary>
    public interface ICacheService
    {
        /// <summary>
        /// Gets the value associated with the specified key from cache,
        /// or sets it using a factory and caches the new value with the specified expiration.
        /// </summary>
        /// <typeparam name="T">Type of cached value.</typeparam>
        /// <param name="key">Unique cache key.</param>
        /// <param name="factory">Factory method to create value if not present.</param>
        /// <param name="absoluteExpiration">Optional absolute expiration.</param>
        /// <returns>Cached value.</returns>
        Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? absoluteExpiration = null);

        /// <summary>
        /// Gets the value associated with the specified key from cache.
        /// Returns default(T) if not found.
        /// </summary>
        /// <typeparam name="T">Type of cached value.</typeparam>
        /// <param name="key">Unique cache key.</param>
        /// <returns>Cached value or default(T) if not found.</returns>
        Task<T> GetAsync<T>(string key);

        /// <summary>
        /// Removes the cached value for the specified key.
        /// </summary>
        /// <param name="key">Cache key.</param>
        void Remove(string key);
    }
}
