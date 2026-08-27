using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using System.Text;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers;
using System.Globalization;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.EitUsers
{

    public class UserKindsRequestHandler(IEitHttpClientFactory clientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
    : BaseExternalApiRequestHandler<UserKindsRequest, List<UserKindResponse>>(configuration, clientFactory, serviceProvider) {
        private static readonly CompositeFormat UserKindsRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.UserKindsRoute);
        protected override async Task<List<UserKindResponse>> ProcessRequest(UserKindsRequest request, CancellationToken cancellationToken) {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture,UserKindsRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<UserKindsRequest, List<UserKindResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false) ?? new List<UserKindResponse>();
        }
    }
}
