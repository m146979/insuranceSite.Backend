using InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist.Health;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Codelist.Health
{
    public class IllnessTypesRequest : BaseExternalApiRequest<List<IllnessTypesResponse>>
    {
    }
}
