using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Supervision;
using System.Text;
using System.Globalization;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Supervision;

public class AddCorpToClientAppRequestHandler
    : BaseExternalApiRequestHandler<AddCorpToClientAppRequest, List<AddCorpToClientAppApiResponse>>
{
    private static readonly CompositeFormat AddCorpToClientAppRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.AddCorpToClientAppRoute);
    public AddCorpToClientAppRequestHandler(
        IEitHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IServiceProvider serviceProvider)
        : base(configuration, httpClientFactory, serviceProvider) {
    }

    protected override async Task<List<AddCorpToClientAppApiResponse>> ProcessRequest(
        AddCorpToClientAppRequest request,
        CancellationToken cancellationToken) {
        var baseUrl = (ApiManagerUrl);
        var fullUrl = string.Format(CultureInfo.InvariantCulture,AddCorpToClientAppRouteCompositeFormat, baseUrl);

        return await SendHttpRequestAsync<AddCorpToClientAppRequest, List<AddCorpToClientAppApiResponse>>(
            HttpMethod.Post, fullUrl, request, cancellationToken).ConfigureAwait(false)
            ?? new List<AddCorpToClientAppApiResponse>();
    }
}
