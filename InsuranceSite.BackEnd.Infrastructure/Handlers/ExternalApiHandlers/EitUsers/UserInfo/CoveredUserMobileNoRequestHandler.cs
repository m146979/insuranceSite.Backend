using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.EitUsers;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.UserInfo
{
    public class CoveredUserMobileNoRequestHandler(IEitHttpClientFactory clientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<CoveredUserMobileNoRequest, CoveredUserMobileNoResponse>(configuration, clientFactory, serviceProvider)
    {
        private static readonly CompositeFormat CoveredUserMobileNoRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.CoveredUserMobileNoRoute);

        protected override async Task<CoveredUserMobileNoResponse> ProcessRequest(CoveredUserMobileNoRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, CoveredUserMobileNoRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<CoveredUserMobileNoRequest, CoveredUserMobileNoResponse>(
                HttpMethod.Post, url, request, cancellationToken).ConfigureAwait(false)
                ?? new CoveredUserMobileNoResponse();
        }
    }
}
