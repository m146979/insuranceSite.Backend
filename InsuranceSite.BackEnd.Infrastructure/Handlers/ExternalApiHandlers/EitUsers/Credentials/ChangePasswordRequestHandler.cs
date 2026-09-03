using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.EitUsers;
using System.Text;
using System.Globalization;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.EitUsers.Credentials
{
    public class ChangePasswordRequestHandler(IEitHttpClientFactory httpClient, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<ChangePasswordRequest>(configuration, httpClient, serviceProvider)
    {
        private static readonly CompositeFormat ChangePasswordRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.ChangePasswordRoute);
        protected async override Task ProcessRequest(ChangePasswordRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, ChangePasswordRouteCompositeFormat, baseUrl);
            await SendHttpRequestAsync<ChangePasswordRequest, Task>(
                HttpMethod.Post, url, request, cancellationToken).ConfigureAwait(false);

        }
    }
}
