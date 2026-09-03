using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Corp;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.InsuranceCorps
{
    public class GetUserCorpRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<GetUserCorpRequest, UserCorpResponse>(configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat GetUserCorpRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.GetUserCorpRoute);
        protected override async Task<UserCorpResponse> ProcessRequest(GetUserCorpRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, GetUserCorpRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<GetUserCorpRequest, UserCorpResponse>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new UserCorpResponse();
        }
    }
}
