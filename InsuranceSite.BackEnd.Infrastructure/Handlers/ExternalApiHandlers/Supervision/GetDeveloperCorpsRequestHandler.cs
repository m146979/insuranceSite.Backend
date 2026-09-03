using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;
using System.Text;
using System.Globalization;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Supervision;

public class GetDeveloperCorpsRequestHandler
    : BaseExternalApiRequestHandler<GetDeveloperCorpsRequest, List<DeveloperCorpApiResponse>>
{
    private static readonly CompositeFormat GetDeveloperCorpByIdRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.GetDeveloperCorpByIdRoute);
    public GetDeveloperCorpsRequestHandler(
        IEitHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IServiceProvider serviceProvider)
        : base(configuration, httpClientFactory, serviceProvider)
    {
    }

    protected override Task<List<DeveloperCorpApiResponse>> ProcessRequest(
        GetDeveloperCorpsRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ProcessRequestAsync(request, cancellationToken);
    }

    private async Task<List<DeveloperCorpApiResponse>> ProcessRequestAsync(
        GetDeveloperCorpsRequest request,
        CancellationToken cancellationToken)
    {
        var baseUrl = (ApiManagerUrl);

        string fullUrl;
        if (request.CorpId.HasValue)
        {
            fullUrl = string.Format(CultureInfo.InvariantCulture, GetDeveloperCorpByIdRouteCompositeFormat, baseUrl, request.CorpId.Value);

            var singleResponse = await SendHttpRequestAsync<GetDeveloperCorpsRequest, DeveloperCorpApiResponse>(
                HttpMethod.Get, fullUrl, request, cancellationToken).ConfigureAwait(false);

            return singleResponse != null
                ? [singleResponse]
                : [];
        }
        else
        {
            fullUrl = string.Format(CultureInfo.InvariantCulture, ApiManagerRoutes.GetDeveloperCorpsRoute, baseUrl);

            return await SendHttpRequestAsync<GetDeveloperCorpsRequest, List<DeveloperCorpApiResponse>>(
                HttpMethod.Get, fullUrl, request, cancellationToken).ConfigureAwait(false)
                ?? [];
        }
    }
}
