using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers.UserMap;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers.UserMap
{
    public class UserMapGetRequest : BaseExternalApiRequest<List<UserMapBaseResponse>>
    {
        [QueryStringParam]
        public required string UserName { get; set; }

    }
}
