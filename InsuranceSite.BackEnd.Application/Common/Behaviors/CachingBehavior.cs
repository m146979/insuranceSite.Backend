using InsuranceSite.BackEnd.Application.Common.Attributes;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.Services.Caching;


using System.Reflection;

namespace InsuranceSite.BackEnd.Application.Behaviors
{
    public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : BaseExternalApiRequest
    {
        private readonly ICacheService _cacheService;

        public CachingBehavior(ICacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken
)
        {
            ArgumentNullException.ThrowIfNull(next);
            ArgumentNullException.ThrowIfNull(request);
            return HandleCoreAsync(request, next);
        }

        private async Task<TResponse> HandleCoreAsync(
            TRequest request,
            RequestHandlerDelegate<TResponse> next
)
        {
            var cacheAttribute = typeof(TResponse).GetCustomAttribute<CacheAttribute>(true);
            if (cacheAttribute == null)
            {
                return await next().ConfigureAwait(false);
            }

            string cacheKey = $"{typeof(TRequest).FullName}:{request.CorpId}";

            var iranTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Iran Standard Time");
            var iranNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, iranTimeZone);
            var iranMidnight = iranNow.Date.AddDays(cacheAttribute.DurationInDays);
            var expiration = iranMidnight - iranNow;

            return await _cacheService.GetOrSetAsync(cacheKey, () => next(), expiration).ConfigureAwait(false);
        }
    }
}
