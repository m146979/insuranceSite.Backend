using InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;


using Microsoft.Extensions.Configuration;

using System.Collections.Generic;
using System.Linq;
using System.Threading;


namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base
{
    public abstract class BaseExternalApiRequestHandler<TRequest>
        : BaseExternalApiHandler, IExternalApiRequestHandler<TRequest>
        where TRequest : BaseExternalApiRequest
    {
        protected BaseExternalApiRequestHandler(
            IConfiguration configuration,
            IEitHttpClientFactory httpClientFactory,
            IServiceProvider serviceProvider)
            : base(configuration, httpClientFactory, serviceProvider)
        {
        }

        public async Task Handle(TRequest request, CancellationToken cancellationToken)
        {
            await ValidateRequest(request, cancellationToken).ConfigureAwait(false);
            await ProcessRequest(request, cancellationToken).ConfigureAwait(false);
        }

        protected abstract Task ProcessRequest(TRequest request, CancellationToken cancellationToken);
    }

    public abstract class BaseExternalApiRequestHandler<TRequest, TResponse>
        : BaseExternalApiHandler, IExternalApiRequestHandler<TRequest, TResponse>
        where TRequest : BaseExternalApiRequest<TResponse>
        where TResponse : class
    {
        protected BaseExternalApiRequestHandler(
            IConfiguration configuration,
            IEitHttpClientFactory httpClientFactory,
            IServiceProvider serviceProvider)
            : base(configuration, httpClientFactory, serviceProvider)
        {
        }

        public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken)
        {
            await ValidateRequest(request, cancellationToken).ConfigureAwait(false);
            var response = await ProcessRequest(request, cancellationToken).ConfigureAwait(false);
            return await ProcessResponse(response, request, cancellationToken).ConfigureAwait(false);
        }

        protected abstract Task<TResponse> ProcessRequest(TRequest request, CancellationToken cancellationToken);

        protected virtual Task<TResponse> ProcessResponse(TResponse response, TRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return ApplyGenericFilter(response, request);
        }

        private static Task<TResponse> ApplyGenericFilter(TResponse response, TRequest request)
        {
            var requestType = request.GetType();
            var filterableInterface = requestType.GetInterfaces()
                .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICustomFilterableRequest<>));

            if (filterableInterface != null)
            {
                var itemType = filterableInterface.GetGenericArguments()[0];
                var filterProperty = requestType.GetProperty(nameof(ICustomFilterableRequest<object>.CustomFilter));
                var filter = filterProperty?.GetValue(request) as Delegate;

                if (filter != null && response is IEnumerable<object> items)
                {
                    var filteredItems = items
                        .Where(item => item != null && itemType.IsAssignableFrom(item.GetType()))
                        .Where(item => (bool)filter.DynamicInvoke(item)!)
                        .ToList();

                    var listType = typeof(List<>).MakeGenericType(itemType);
                    var filteredList = Activator.CreateInstance(listType);
                    var addMethod = listType.GetMethod("Add");

                    foreach (var item in filteredItems)
                        addMethod?.Invoke(filteredList, new[] { item });

                    return Task.FromResult((TResponse)filteredList!)!;
                }
            }

            return Task.FromResult(response);
        }
    }
}
