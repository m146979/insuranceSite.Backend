using InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Corp
{
    public class GetUserCorpRequest : BaseExternalApiRequest<UserCorpResponse>
    {
        [HeaderParam]
        public string AuthenticationToken { get; set; } = null!;
    }
}
