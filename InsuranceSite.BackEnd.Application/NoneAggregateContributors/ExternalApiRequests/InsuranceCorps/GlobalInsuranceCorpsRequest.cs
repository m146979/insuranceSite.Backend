using InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS;
using InsuranceSite.BackEnd.Application.Common.Attributes;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.InsuranceCorps
{
    [Cache]
    public class GlobalInsuranceCorpsRequest : BaseExternalApiRequest<List<GlobalInsuranceCorpsResponse>>
    {
    }
}
