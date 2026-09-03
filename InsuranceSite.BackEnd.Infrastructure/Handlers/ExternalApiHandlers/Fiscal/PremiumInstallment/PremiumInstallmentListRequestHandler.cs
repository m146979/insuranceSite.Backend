using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Fiscal.PremiumInstallment;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Fiscal.PremiumInstallment;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Fiscal.PremiumInstallment
{
    public class PremiumInstallmentListRequestHandler(
        IConfiguration configuration,
        IEitHttpClientFactory httpClientFactory,
        IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<PremiumInstallmentListRequest, List<PremiumInstallmentResponse>>(
            configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat PremiumInstallmentListRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.PremiumInstallmentListRoute);
        protected override Task<List<PremiumInstallmentResponse>> ProcessRequest(
            PremiumInstallmentListRequest request,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return ProcessRequestAsync(request, cancellationToken);
        }

        private async Task<List<PremiumInstallmentResponse>> ProcessRequestAsync(
            PremiumInstallmentListRequest request,
            CancellationToken cancellationToken)
        {
            if (request.PolicyId.HasValue)
                request.Filter = $"PolicyId eq {request.PolicyId.Value}";

            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, PremiumInstallmentListRouteCompositeFormat, baseUrl);

            return (await SendHttpRequestAsync<PremiumInstallmentListRequest, List<PremiumInstallmentResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false))
                ?? [];
        }
    }
}
