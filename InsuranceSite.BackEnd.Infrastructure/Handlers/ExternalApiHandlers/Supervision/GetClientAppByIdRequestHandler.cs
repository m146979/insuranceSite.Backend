using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;
using System.Text;
using System.Globalization;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Supervision;

public class GetClientAppByIdRequestHandler
    : BaseExternalApiRequestHandler<GetClientAppByIdRequest, ClientAppApiResponse>
{
    private static readonly CompositeFormat GetClientAppRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.GetClientAppRoute);
    public GetClientAppByIdRequestHandler(
        IEitHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IServiceProvider serviceProvider)
        : base(configuration, httpClientFactory, serviceProvider)
    {
    }

    protected override Task<ClientAppApiResponse> ProcessRequest(
        GetClientAppByIdRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ProcessRequestAsync(request, cancellationToken);
    }

    private async Task<ClientAppApiResponse> ProcessRequestAsync(
        GetClientAppByIdRequest request,
        CancellationToken cancellationToken)
    {
        var baseUrl = (ApiManagerUrl);
        var fullUrl = string.Format(CultureInfo.InvariantCulture, GetClientAppRouteCompositeFormat, baseUrl, request.ClientAppId);

        return await SendHttpRequestAsync<GetClientAppByIdRequest, ClientAppApiResponse>(
            HttpMethod.Get, fullUrl, request, cancellationToken).ConfigureAwait(false)
            ?? new ClientAppApiResponse();
    }
}
