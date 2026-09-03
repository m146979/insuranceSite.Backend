using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.VerificationToken;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.VerificationToken;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;
using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Authentication.VerificationToken
{
    public class VerificationTokenConfirmationRequestHandler(
        IEitHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<VerificationTokenConfirmationRequest, VerificationTokenConfirmationResponse>(
            configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat VerificationTokenConfirmationRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.VerificationTokenConfirmationRoute);
        protected override async Task<VerificationTokenConfirmationResponse> ProcessRequest(
            VerificationTokenConfirmationRequest request,
            CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, VerificationTokenConfirmationRouteCompositeFormat, baseUrl);
            return (await SendHttpRequestAsync<VerificationTokenConfirmationRequest, VerificationTokenConfirmationResponse>(
                HttpMethod.Post, url, request, cancellationToken).ConfigureAwait(false))
                ?? new VerificationTokenConfirmationResponse { IsSuccess = false, Message = "No response from server" };
        }
    }
}
