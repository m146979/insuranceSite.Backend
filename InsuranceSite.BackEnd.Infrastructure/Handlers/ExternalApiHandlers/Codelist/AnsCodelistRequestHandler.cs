using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Codelist.Ans;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Codelist
{
    public class AnsCodelistRequestHandler(IConfiguration configuration, IEitHttpClientFactory httpClientFactory, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<AnsCodelistRequest, List<AnsCodelistResponse>>(configuration, httpClientFactory, serviceProvider) {
            private static readonly CompositeFormat AnsCodelistRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.AnsCodelistRoute);

        protected override async Task<List<AnsCodelistResponse>> ProcessRequest(AnsCodelistRequest request, CancellationToken cancellationToken) {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture,AnsCodelistRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<AnsCodelistRequest, List<AnsCodelistResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new List<AnsCodelistResponse>();

        }
    }
}
