using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Fiscal.Loan.LoanInfo;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Life.LifePolicy;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Fiscal.Loan.LoanInfo;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Life.LifePolicy;
using InsuranceSite.BackEnd.Common.Routes;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Fiscal.Loan.LoanInfo
{
    public class GetLoanInfoRequestHandler
        (IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<GetLoanInfoRequest, GetLoanInfoResponse>(configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat GetLoanInfoCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.GetLoanInfo);
        protected override async Task<GetLoanInfoResponse> ProcessRequest(GetLoanInfoRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, GetLoanInfoCompositeFormat, baseUrl);
            return (await SendHttpRequestAsync<GetLoanInfoRequest, GetLoanInfoResponse>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false))
                ?? new GetLoanInfoResponse();
        }
    }
}
