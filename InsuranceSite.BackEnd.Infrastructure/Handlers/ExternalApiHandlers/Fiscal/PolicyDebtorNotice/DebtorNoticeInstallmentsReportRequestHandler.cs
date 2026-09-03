using Application.ExternalApiRequests.Fiscal.PolicyDebtorNotice;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;
using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Fiscal.PolicyDebtorNotice
{
    public class DebtorNoticeInstallmentsReportRequestHandler(
        IEitHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<DebtorNoticeInstallmentsReportRequest, byte[]>(
            configuration, httpClientFactory, serviceProvider)
    {
        private static readonly CompositeFormat DebtorNoticeInstallmentsReportRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.DebtorNoticeInstallmentsReportRoute);
        protected override async Task<byte[]> ProcessRequest(
            DebtorNoticeInstallmentsReportRequest request,
            CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, DebtorNoticeInstallmentsReportRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<DebtorNoticeInstallmentsReportRequest, byte[]>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false) ?? Array.Empty<byte>();
        }
    }
}
