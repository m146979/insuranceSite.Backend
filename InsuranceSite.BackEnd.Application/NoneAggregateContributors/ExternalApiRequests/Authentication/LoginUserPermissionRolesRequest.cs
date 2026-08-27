using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication;
using MediatR;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication
{
    public class LoginUserPermissionRolesRequest : BaseExternalApiRequest<List<UserRolePermissionResponse>>
    {

    }
}
