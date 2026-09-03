using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.App;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.App;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.BaseInfo.App
{
    public class GetClientAppRequestHandler : BaseExternalApiRequestHandler<GetClientAppRequest, ClientAppDetailResponse>
    {
        private static readonly CompositeFormat GetClientAppRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.GetClientAppRoute);
        public GetClientAppRequestHandler(
            IEitHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IServiceProvider serviceProvider)
            : base(configuration, httpClientFactory, serviceProvider)
        {
        }

        protected override Task<ClientAppDetailResponse> ProcessRequest(
            GetClientAppRequest request,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return ProcessRequestAsync(request, cancellationToken);
        }

        private async Task<ClientAppDetailResponse> ProcessRequestAsync(
            GetClientAppRequest request,
            CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, GetClientAppRouteCompositeFormat, baseUrl, request.AppId);

            return await SendHttpRequestAsync<GetClientAppRequest, ClientAppDetailResponse>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new ClientAppDetailResponse();
        }
    }
}
