using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers
{
    public class TerminateSessionRequest : BaseExternalApiRequest<BaseBooleanResponse>
    {
        [UrlParam]
        public int SessionId { get; set; }
    }
}
