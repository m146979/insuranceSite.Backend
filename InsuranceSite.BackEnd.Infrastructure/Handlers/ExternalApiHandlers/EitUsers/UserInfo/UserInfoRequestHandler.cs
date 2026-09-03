using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.UserInfo;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.UserInfo;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.UserInfo
{
    public class UserInfoRequestHandler(IEitHttpClientFactory clientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<UserInfoRequest, UserInfoQueryResponse>(configuration, clientFactory, serviceProvider)
    {
        private static readonly CompositeFormat GetUserInfoRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.GetUserInfoRoute);

        protected override async Task<UserInfoQueryResponse> ProcessRequest(UserInfoRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, GetUserInfoRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<UserInfoRequest, UserInfoQueryResponse>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new UserInfoQueryResponse();
        }
    }
}
