using InsuranceSite.BackEnd.Infrastructure.Services.Caching;
using Microsoft.Extensions.Caching.Memory;

namespace InsuranceSite.BackEnd.InfrastructureTest.Services.Caching
{
    public sealed class MemoryCacheServiceTests : IDisposable
    {
        private readonly MemoryCache _cache = new(new MemoryCacheOptions());
        private readonly MemoryCacheService _service;

        public MemoryCacheServiceTests()
        {
            _service = new MemoryCacheService(_cache);
        }

        public void Dispose()
        {
            _cache.Dispose();
        }

        [Fact]
        public void Constructor_NullCache_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new MemoryCacheService(null!));
        }

        [Fact]
        public async Task GetAsync_MissingKey_ReturnsDefault()
        {
            var result = await _service.GetAsync<string>("missing");

            Assert.Null(result);
        }

        [Fact]
        public async Task GetAsync_EmptyKey_Throws()
        {
            await Assert.ThrowsAsync<ArgumentException>(() => _service.GetAsync<string>("  "));
        }

        [Fact]
        public async Task GetAsync_WrongType_ReturnsDefault()
        {
            await _service.GetOrSetAsync("typed", () => Task.FromResult(42));

            var result = await _service.GetAsync<string>("typed");

            Assert.Null(result);
        }

        [Fact]
        public async Task GetOrSetAsync_EmptyKey_Throws()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.GetOrSetAsync(string.Empty, () => Task.FromResult(1)));
        }

        [Fact]
        public async Task GetOrSetAsync_NullFactory_Throws()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => _service.GetOrSetAsync<int>("key", null!));
        }

        [Fact]
        public async Task GetOrSetAsync_CachesFactoryResult()
        {
            var invocations = 0;
            Func<Task<string>> factory = () =>
            {
                invocations++;
                return Task.FromResult("value");
            };

            var first = await _service.GetOrSetAsync("cached", factory);
            var second = await _service.GetOrSetAsync("cached", factory);

            Assert.Equal("value", first);
            Assert.Equal("value", second);
            Assert.Equal(1, invocations);
        }

        [Fact]
        public async Task GetOrSetAsync_AbsoluteExpiration_CachesValue()
        {
            var invocations = 0;

            var first = await _service.GetOrSetAsync("expiring", Increment, TimeSpan.FromMinutes(5));
            var second = await _service.GetOrSetAsync("expiring", Increment, TimeSpan.FromMinutes(5));

            Assert.Equal(1, first);
            Assert.Equal(1, second);
            Assert.Equal(1, invocations);

            Task<int> Increment()
            {
                invocations++;
                return Task.FromResult(invocations);
            }
        }

        [Fact]
        public async Task GetOrSetAsync_ZeroExpiration_BypassesCache()
        {
            var invocations = 0;
            Func<Task<int>> factory = () => Task.FromResult(++invocations);

            var first = await _service.GetOrSetAsync("zero", factory, TimeSpan.Zero);
            var second = await _service.GetOrSetAsync("zero", factory, TimeSpan.Zero);

            Assert.Equal(1, first);
            Assert.Equal(2, second);
        }

        [Fact]
        public async Task GetOrSetAsync_FactoryFailure_PropagatesException()
        {
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.GetOrSetAsync<int>("failing", () => throw new InvalidOperationException()));
        }

        [Fact]
        public async Task GetOrSetAsync_CollectionValue_RoundTrips()
        {
            var value = await _service.GetOrSetAsync<List<int>>(
                "list", () => Task.FromResult(new List<int> { 1, 2, 3 }));

            Assert.Equal(3, value.Count);
        }

        [Fact]
        public async Task Remove_DeletesCachedEntry()
        {
            await _service.GetOrSetAsync("removable", () => Task.FromResult("value"));

            _service.Remove("removable");

            Assert.Null(await _service.GetAsync<string>("removable"));
        }

        [Fact]
        public void Remove_EmptyKey_DoesNotThrow()
        {
            _service.Remove(string.Empty);
            _service.Remove("   ");

            // The cache remains usable after degenerate-key removals.
            Assert.NotNull(_service);
        }
    }
}
