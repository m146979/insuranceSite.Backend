using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.Otp;
using System.Text;
using System.Globalization;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Authentication.Otp
{
    public class SendOtpToUserRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<SendOtpToUserRequest>(configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat SendOtpToUserRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.SendOtpToUserRoute);

        protected override async Task ProcessRequest(SendOtpToUserRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, SendOtpToUserRouteCompositeFormat, baseUrl);
            await SendHttpRequestAsync<SendOtpToUserRequest, Task>(
               HttpMethod.Post, url, request, cancellationToken).ConfigureAwait(false)
               ;
        }
    }
}
