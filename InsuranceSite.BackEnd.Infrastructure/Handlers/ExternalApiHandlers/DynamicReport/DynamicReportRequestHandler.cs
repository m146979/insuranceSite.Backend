using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.DynamicReport;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.DynamicReport;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

using System.Collections.Generic;
using System.Linq;



namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.DynamicReport
{
    public class DynamicReportRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
            : BaseExternalApiRequestHandler<GetRawDynamicReportRequest, RawDynamicReportResponse>(configuration, httpClientFactory, serviceProvider)
    {
        protected override Task<RawDynamicReportResponse> ProcessRequest(GetRawDynamicReportRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return ProcessRequestAsync(request, cancellationToken);
        }

        private async Task<RawDynamicReportResponse> ProcessRequestAsync(GetRawDynamicReportRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var fullUrl = $"{baseUrl}/{ApiManagerRoutes.BaseUrl}/{request.ApiUrl}";

            var method = request.HttpMethod.ToUpperInvariant() switch
            {
                "GET" => HttpMethod.Get,
                "POST" => HttpMethod.Post,
                "PUT" => HttpMethod.Put,
                "PATCH" => HttpMethod.Patch,
                "DELETE" => HttpMethod.Delete,
                _ => throw new InvalidOperationException($"Unsupported report HTTP method: {request.HttpMethod}")
            };

            return await SendHttpRequestAsync<GetRawDynamicReportRequest, RawDynamicReportResponse>(
                method, fullUrl, request, cancellationToken).ConfigureAwait(false)
                ?? new RawDynamicReportResponse();
        }
    }
}
