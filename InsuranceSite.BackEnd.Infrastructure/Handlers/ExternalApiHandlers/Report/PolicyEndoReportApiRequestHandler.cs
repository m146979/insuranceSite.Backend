
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;
using System.Text;
using System.Globalization;

using Application.ExternalApiRequests.Report;
using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace Application.ExternalApiHandlers.Report
{
    public class PolicyEndoReportApiRequestHandler : BaseExternalApiRequestHandler<PolicyEndoReportApiRequest, byte[]>
    {
        private static readonly CompositeFormat FullDomainUrlCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.FullDomainUrl);
        public PolicyEndoReportApiRequestHandler(IConfiguration configuration, IEitHttpClientFactory httpClientFactory, IServiceProvider serviceProvider)
            : base(configuration, httpClientFactory, serviceProvider) { }
        protected override Task<byte[]> ProcessRequest(PolicyEndoReportApiRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return ProcessRequestAsync(request, cancellationToken);
        }

        private async Task<byte[]> ProcessRequestAsync(PolicyEndoReportApiRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = string.Format(CultureInfo.InvariantCulture, FullDomainUrlCompositeFormat, ApiManagerUrl);
            var url = $"{baseUrl}/{request.ReportUrl}";
            var response = await SendHttpRequestAsync<PolicyEndoReportApiRequest, byte[]>(HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false);
            return response!;
        }
    }
}
