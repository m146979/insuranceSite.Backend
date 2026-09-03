using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Life.LifePolicy;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Life.LifePolicy;
using InsuranceSite.BackEnd.Common.Routes;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Life.LifePolicy
{
    public class LifePolicyInfoInquiryInsuredRequestHandler
        (IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<LifePolicyInfoInquiryInsuredRequest, LifePolicyInfoInquiryInsuredResponse>(configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat LifePolicyInfoInquiryInsuredPeopleCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.LifePolicyInfoInquiryInsuredPeople);
        protected override async Task<LifePolicyInfoInquiryInsuredResponse> ProcessRequest(LifePolicyInfoInquiryInsuredRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, LifePolicyInfoInquiryInsuredPeopleCompositeFormat, baseUrl);
            return (await SendHttpRequestAsync<LifePolicyInfoInquiryInsuredRequest, LifePolicyInfoInquiryInsuredResponse>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false))
                ?? new LifePolicyInfoInquiryInsuredResponse();
        }
    }
}
