using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;
using System.Text;
using System.Globalization;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Supervision;

public class GetProviderAppsRequestHandler
    : BaseExternalApiRequestHandler<GetProviderAppsRequest, List<ProviderAppResponse>>
{
    private static readonly CompositeFormat GetProviderAppsRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.GetProviderAppsRoute);
    public GetProviderAppsRequestHandler(
        IEitHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IServiceProvider serviceProvider)
        : base(configuration, httpClientFactory, serviceProvider) {
    }

    protected override async Task<List<ProviderAppResponse>> ProcessRequest(
        GetProviderAppsRequest request,
        CancellationToken cancellationToken) {
        var baseUrl = (ApiManagerUrl);
        var fullUrl = string.Format(CultureInfo.InvariantCulture,GetProviderAppsRouteCompositeFormat, baseUrl);

        return await SendHttpRequestAsync<GetProviderAppsRequest, List<ProviderAppResponse>>(
            HttpMethod.Post, fullUrl, request, cancellationToken).ConfigureAwait(false)
            ?? new List<ProviderAppResponse>();
    }
}
