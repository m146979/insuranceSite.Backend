using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;
using System.Text;
using System.Globalization;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Supervision;

public class UpdateClientAppRequestHandler
    : BaseExternalApiRequestHandler<UpdateClientAppRequest, UpdateClientAppApiResponse>
{
    private static readonly CompositeFormat EditClientAppRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.EditClientAppRoute);
    public UpdateClientAppRequestHandler(
        IEitHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IServiceProvider serviceProvider)
        : base(configuration, httpClientFactory, serviceProvider)
    {
    }

    protected override Task<UpdateClientAppApiResponse> ProcessRequest(
        UpdateClientAppRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ProcessRequestAsync(request, cancellationToken);
    }

    private async Task<UpdateClientAppApiResponse> ProcessRequestAsync(
        UpdateClientAppRequest request,
        CancellationToken cancellationToken)
    {
        var baseUrl = (ApiManagerUrl);
        var fullUrl = string.Format(CultureInfo.InvariantCulture, EditClientAppRouteCompositeFormat, baseUrl, request.ClientAppId);

        return await SendHttpRequestAsync<UpdateClientAppRequest, UpdateClientAppApiResponse>(
            HttpMethod.Put, fullUrl, request, cancellationToken).ConfigureAwait(false)
            ?? new UpdateClientAppApiResponse();
    }
}
