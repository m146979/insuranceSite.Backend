using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;
using System.Text;
using System.Globalization;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Supervision;

public class CreateDeveloperCorpRequestHandler
    : BaseExternalApiRequestHandler<CreateDeveloperCorpRequest, CreateDeveloperCorpApiResponse>
{
    private static readonly CompositeFormat CreateDeveloperCorpRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.CreateDeveloperCorpRoute);
    public CreateDeveloperCorpRequestHandler(
        IEitHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IServiceProvider serviceProvider)
        : base(configuration, httpClientFactory, serviceProvider)
    {
    }

    protected override async Task<CreateDeveloperCorpApiResponse> ProcessRequest(
        CreateDeveloperCorpRequest request,
        CancellationToken cancellationToken)
    {
        var baseUrl = (ApiManagerUrl);
        var fullUrl = string.Format(CultureInfo.InvariantCulture, CreateDeveloperCorpRouteCompositeFormat, baseUrl);

        return await SendHttpRequestAsync<CreateDeveloperCorpRequest, CreateDeveloperCorpApiResponse>(
            HttpMethod.Post, fullUrl, request, cancellationToken).ConfigureAwait(false)
            ?? new CreateDeveloperCorpApiResponse();
    }
}
