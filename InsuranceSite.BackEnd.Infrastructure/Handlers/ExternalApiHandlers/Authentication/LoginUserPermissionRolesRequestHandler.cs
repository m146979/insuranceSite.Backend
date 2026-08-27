using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;

namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Authentication
{
    public class LoginUserPermissionRolesRequestHandler(IEitHttpClientFactory httpClientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<LoginUserPermissionRolesRequest, List<UserRolePermissionResponse>>(configuration, httpClientFactory, serviceProvider) {
            private static readonly CompositeFormat LoginUserPermissionRolesRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.LoginUserPermissionRolesRoute);
        protected override async Task<List<UserRolePermissionResponse>> ProcessRequest(LoginUserPermissionRolesRequest request, CancellationToken cancellationToken) {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture,LoginUserPermissionRolesRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<LoginUserPermissionRolesRequest, List<UserRolePermissionResponse>>(
                HttpMethod.Get, url, request, cancellationToken).ConfigureAwait(false)
                ?? new List<UserRolePermissionResponse>();
        }
    }
}
