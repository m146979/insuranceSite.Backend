using MediatR;
using MapsterMapper;
using Microsoft.Extensions.Caching.Memory;
using Moq;

using InsuranceSite.BackEnd.Application.Behaviors;
using InsuranceSite.BackEnd.Application.Common.Attributes;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.Services.Caching;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Behaviors
{
    public class CachingBehaviorTests
    {
        private readonly Mock<ICacheService> _cacheService = new();

        private sealed class UnCachedRequest : BaseExternalApiRequest
        {
        }

        private sealed class UnCachedResponse
        {
            public string Value { get; set; } = "fresh";
        }

        [Cache(1)]
        private sealed class CachedResponse
        {
            public string Value { get; set; } = "fresh";
        }

        private sealed class CachedRequest : BaseExternalApiRequest
        {
        }

        [Fact]
        public async Task Handle_ResponseWithoutCacheAttribute_CallsNextDirectly()
        {
            var behavior = new CachingBehavior<UnCachedRequest, UnCachedResponse>(_cacheService.Object);
            var next = new RequestHandlerDelegate<UnCachedResponse>(() => Task.FromResult(new UnCachedResponse()));
            var request = new UnCachedRequest();

            var result = await behavior.Handle(request, next, CancellationToken.None);

            Assert.Equal("fresh", result.Value);
            _cacheService.Verify(c => c.GetOrSetAsync(It.IsAny<string>(), It.IsAny<Func<Task<UnCachedResponse>>>(), It.IsAny<TimeSpan>()), Times.Never);
        }

        [Fact]
        public async Task Handle_ResponseWithCacheAttribute_UsesCache()
        {
            var behavior = new CachingBehavior<CachedRequest, CachedResponse>(_cacheService.Object);
            var cached = new CachedResponse { Value = "from-cache" };
            _cacheService.Setup(c => c.GetOrSetAsync(It.IsAny<string>(), It.IsAny<Func<Task<CachedResponse>>>(), It.IsAny<TimeSpan>()))
                .ReturnsAsync(cached);
            var nextCalled = false;
            var next = new RequestHandlerDelegate<CachedResponse>(() =>
            {
                nextCalled = true;
                return Task.FromResult(new CachedResponse());
            });

            var result = await behavior.Handle(new CachedRequest(), next, CancellationToken.None);

            Assert.Equal("from-cache", result.Value);
            Assert.False(nextCalled);
            _cacheService.Verify(c => c.GetOrSetAsync(
                It.Is<string>(k => k.Contains(nameof(CachedRequest))),
                It.IsAny<Func<Task<CachedResponse>>>(),
                It.IsAny<TimeSpan>()), Times.Once);
        }

        [Fact]
        public async Task Handle_NullRequest_Throws()
        {
            var behavior = new CachingBehavior<UnCachedRequest, UnCachedResponse>(_cacheService.Object);
            var next = new RequestHandlerDelegate<UnCachedResponse>(() => Task.FromResult(new UnCachedResponse()));

            await Assert.ThrowsAsync<ArgumentNullException>(
                () => behavior.Handle(null!, next, CancellationToken.None));
        }
    }
}
