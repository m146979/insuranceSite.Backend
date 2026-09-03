using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.EitUsers
{
    public class GetSessionsODataRequestHandler : BaseExternalApiRequestHandler<GetSessionsODataRequest, List<SessionResponse>>
    {
        public GetSessionsODataRequestHandler(IConfiguration configuration, IEitHttpClientFactory httpClientFactory, IServiceProvider serviceProvider)
            : base(configuration, httpClientFactory, serviceProvider)
        {
        }

        protected override Task<List<SessionResponse>> ProcessRequest(GetSessionsODataRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            return ProcessRequestAsync(request, cancellationToken);
        }

        private async Task<List<SessionResponse>> ProcessRequestAsync(GetSessionsODataRequest request, CancellationToken cancellationToken)
        {
            request.Top = 20;
            request.Skip = 0;

            var baseUrl = (ApiManagerUrl);
            var url = $"{baseUrl}{ApiManagerRoutes.SessionsODataRoute}";
            var response = await SendHttpRequestAsync<GetSessionsODataRequest, List<SessionResponse>>(
                HttpMethod.Post,
                url,
                request,
                cancellationToken).ConfigureAwait(false);

            return response ?? [];
        }
    }
}
