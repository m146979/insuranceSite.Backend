using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers.UserMap;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers.UserMap;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.EitUsers.UserMap
{
    internal class UserMapUpdateRequestHandler(IEitHttpClientFactory clientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<UserMapUpdateRequest, UserMapUpdateResponse>(configuration, clientFactory, serviceProvider)
    {
        private static readonly CompositeFormat UserMapUpdateRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.UserMapUpdateRoute);
        protected override async Task<UserMapUpdateResponse> ProcessRequest(UserMapUpdateRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, UserMapUpdateRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<UserMapUpdateRequest, UserMapUpdateResponse>(
                HttpMethod.Put, url, request,
                cancellationToken).ConfigureAwait(false) ?? new UserMapUpdateResponse();
        }
    }
}
