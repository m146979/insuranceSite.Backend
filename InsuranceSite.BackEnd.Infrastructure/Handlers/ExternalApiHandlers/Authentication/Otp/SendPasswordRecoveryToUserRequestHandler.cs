using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.Otp;
using System.Text;
using System.Globalization;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Authentication.Otp
{
    public class SendPasswordRecoveryToUserRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<SendPasswordRecoveryToUserRequest>(configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat SendPasswordRecoveryToUserCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.SendPasswordRecoveryToUser);

        protected override async Task ProcessRequest(SendPasswordRecoveryToUserRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, SendPasswordRecoveryToUserCompositeFormat, baseUrl);
            await SendHttpRequestAsync<SendPasswordRecoveryToUserRequest, Task>(
               HttpMethod.Post, url, request, cancellationToken).ConfigureAwait(false)
               ;
        }
    }
}
