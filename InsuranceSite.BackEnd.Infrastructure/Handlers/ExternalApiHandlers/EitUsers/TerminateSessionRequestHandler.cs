using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.EitUsers
{
    public class TerminateSessionRequestHandler : BaseExternalApiRequestHandler<TerminateSessionRequest, BaseBooleanResponse>
    {
        public TerminateSessionRequestHandler(IConfiguration configuration, IEitHttpClientFactory httpClientFactory, IServiceProvider serviceProvider)
            : base(configuration, httpClientFactory, serviceProvider)
        {
        }

        protected override async Task<BaseBooleanResponse> ProcessRequest(TerminateSessionRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = $"{baseUrl}{ApiManagerRoutes.TerminateSessionRoute}";

            var response = await SendHttpRequestAsync<TerminateSessionRequest, BaseBooleanResponse>(
                HttpMethod.Put,
                url,
                request,
                cancellationToken).ConfigureAwait(false);

            return response ?? new BaseBooleanResponse { Value = false };
        }
    }
}
