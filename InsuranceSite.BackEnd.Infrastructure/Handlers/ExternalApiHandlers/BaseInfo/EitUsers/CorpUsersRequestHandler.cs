using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.EitUsers;
using System.Text;
using System.Globalization;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.BaseInfo.App
{
    public class CorpUsersRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<CorpUsersRequest, List<CorpUserResponse>>(configuration, httpClientFactory, serviceProvider) {
            private static readonly CompositeFormat CorpUsersRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.CorpUsersRoute);

        protected override async Task<List<CorpUserResponse>> ProcessRequest(CorpUsersRequest request, CancellationToken cancellationToken) {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture,CorpUsersRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<CorpUsersRequest, List<CorpUserResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new List<CorpUserResponse>();
        }
    }
    public class CorpUserRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
    : BaseExternalApiRequestHandler<CorpUserRequest, List<CorpUserResponse>>(configuration, httpClientFactory, serviceProvider) {

        protected override async Task<List<CorpUserResponse>> ProcessRequest(CorpUserRequest request, CancellationToken cancellationToken) {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture,ApiManagerRoutes.CorpUserRoute, baseUrl);
            return await SendHttpRequestAsync<CorpUserRequest, List<CorpUserResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new List<CorpUserResponse>();
        }
    }
}
