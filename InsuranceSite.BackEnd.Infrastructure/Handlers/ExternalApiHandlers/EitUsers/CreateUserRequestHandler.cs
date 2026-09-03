using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;
using System.Text;
using System.Globalization;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers;

using InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.Base;

using InsuranceSite.BackEnd.Common.Routes;
using Microsoft.Extensions.Configuration;


namespace InsuranceSite.BackEnd.Infrastructure.Handlers.ExternalApiHandlers.EitUsers
{
    public class CreateUserRequestHandler(IEitHttpClientFactory clientFactory, IConfiguration configuration, IServiceProvider serviceProvider)
        : BaseExternalApiRequestHandler<CreateUserRequest, CreateUserResponse>(configuration, clientFactory, serviceProvider)
    {
        private static readonly CompositeFormat CreateUserRouteCompositeFormat = CompositeFormat.Parse(ApiManagerRoutes.CreateUserRoute);
        protected override async Task<CreateUserResponse> ProcessRequest(CreateUserRequest request, CancellationToken cancellationToken)
        {
            var baseUrl = (ApiManagerUrl);
            var url = string.Format(CultureInfo.InvariantCulture, CreateUserRouteCompositeFormat, baseUrl);
            return await SendHttpRequestAsync<CreateUserRequest, CreateUserResponse>(
                HttpMethod.Post, url, request,
                cancellationToken).ConfigureAwait(false) ?? new CreateUserResponse();
        }
    }
}
