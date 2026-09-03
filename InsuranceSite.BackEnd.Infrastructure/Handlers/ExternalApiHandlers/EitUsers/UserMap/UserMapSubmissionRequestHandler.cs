using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers.UserMap;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers.UserMap;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.EitUsers.UserMap
{
    internal class UserMapSubmissionRequestHandler(IEitHttpClientFactory clientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<UserMapSubmissionRequest, UserMapSubmissionResponse>(configuration, clientFactory, serviceProvider)
    {
        private static readonly CompositeFormat UserMapRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.UserMapRoute);
        protected override async Task<UserMapSubmissionResponse> ProcessRequest(UserMapSubmissionRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, UserMapRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<UserMapSubmissionRequest, UserMapSubmissionResponse>(
                HttpMethod.Post, url, request,
                cancellationToken).ConfigureAwait(false) ?? new UserMapSubmissionResponse();
        }
    }
}
