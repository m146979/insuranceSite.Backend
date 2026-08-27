using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.EitUsers
{
    public class CorpUserRequest : BaseODataRequest<List<CorpUserResponse>>
    {

        [UrlParam]
        public int UserId { get; set; }

    }
    public class CorpUsersRequest : BaseODataRequest<List<CorpUserResponse>>
    {

    }
}
