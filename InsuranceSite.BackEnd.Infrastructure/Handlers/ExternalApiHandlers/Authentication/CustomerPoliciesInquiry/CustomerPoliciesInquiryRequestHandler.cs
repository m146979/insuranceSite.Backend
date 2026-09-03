using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.CustomerPoliciesInquiry;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.CustomerPoliciesInquiry;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;
using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Authentication.CustomerPoliciesInquiry
{
    public class CustomerPoliciesInquiryRequestHandler(
        IEitHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<CustomerPoliciesInquiryRequest, CustomerPoliciesInquiryResponse>(
            configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat CustomerPoliciesInquiryRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.CustomerPoliciesInquiryRoute);
        protected override Task<CustomerPoliciesInquiryResponse> ProcessRequest(
            CustomerPoliciesInquiryRequest request,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return ProcessRequestAsync(request, cancellationToken);
        }

        private async Task<CustomerPoliciesInquiryResponse> ProcessRequestAsync(
            CustomerPoliciesInquiryRequest request,
            CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, CustomerPoliciesInquiryRouteCompositeFormat, baseUrl);
            return (await SendHttpRequestAsync<CustomerPoliciesInquiryRequest, CustomerPoliciesInquiryResponse>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false))
                ?? new CustomerPoliciesInquiryResponse();
        }
    }
}
