using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.Otp;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.Otp;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Authentication.Otp
{
    public class VerifyUserOtpCodeRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<VerifyUserOtpCodeRequest, VerifyUserOtpCodeResponse>(configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat VerifyUserOtpRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.VerifyUserOtpRoute);

        protected override async Task<VerifyUserOtpCodeResponse> ProcessRequest(VerifyUserOtpCodeRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, VerifyUserOtpRouteCompositeFormat, baseUrl);
            return (await SendHttpRequestAsync<VerifyUserOtpCodeRequest, VerifyUserOtpCodeResponse>(
               HttpMethod.Post, url, request, cancellationToken).ConfigureAwait(false)) ?? new VerifyUserOtpCodeResponse { Value = false }
               ;
        }
    }
}
