using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;
using System.Text;
using System.Globalization;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Supervision;

public class CreateClientAppRequestHandler
    : BaseExternalApiRequestHandler<CreateClientAppRequest, CreateClientAppApiResponse>
{
    private static readonly CompositeFormat CreateClientAppRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.CreateClientAppRoute);
    public CreateClientAppRequestHandler(
        IEitHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IServiceProvider serviceProvider)
        : base(configuration, httpClientFactory, serviceProvider)
    {
    }

    protected override async Task<CreateClientAppApiResponse> ProcessRequest(
        CreateClientAppRequest request,
        CancellationToken cancellationToken)
    {
        var baseUrl = (ApiManagerUrl);
        var fullUrl = string.Format(CultureInfo.InvariantCulture, CreateClientAppRouteCompositeFormat, baseUrl);

        return await SendHttpRequestAsync<CreateClientAppRequest, CreateClientAppApiResponse>(
            HttpMethod.Post, fullUrl, request, cancellationToken).ConfigureAwait(false)
            ?? new CreateClientAppApiResponse();
    }
}
