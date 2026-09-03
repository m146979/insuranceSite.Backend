using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.UserInfo;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.UserInfo;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.EitUsers.UserInfo
{
    public class UserEditRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<UserEditRequest, UserEditResponse>(configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat EditUserRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.EditUserRoute);

        protected override Task<UserEditResponse> ProcessRequest(UserEditRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return ProcessRequestAsync(request, cancellationToken);
        }

        private async Task<UserEditResponse> ProcessRequestAsync(UserEditRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, EditUserRouteCompositeFormat, baseUrl);
            return (await SendHttpRequestAsync<UserEditRequest, UserEditResponse>(
               HttpMethod.Post, url, request, cancellationToken).ConfigureAwait(false)) ?? new UserEditResponse();
        }
    }
}
