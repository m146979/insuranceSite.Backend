using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.EitUsers;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers
{
    public class CoveredUserMobileNoRequest : BaseExternalApiRequest<CoveredUserMobileNoResponse>
    {
        [BodyParam]
        public required string UserName { get; set; }
    }
}
