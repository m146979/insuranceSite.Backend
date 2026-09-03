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
    public class GetCommitmentsReportRequestHandler
        (IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<GetCommitmentsReportRequest, byte[]>(configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat GetCommitmentsReportCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.GetCommitmentsReport);
        protected override async Task<byte[]> ProcessRequest(GetCommitmentsReportRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, GetCommitmentsReportCompositeFormat, baseUrl);
            return (await SendHttpRequestAsync<GetCommitmentsReportRequest, byte[]>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false))
                ?? [];
        }
    }
}
