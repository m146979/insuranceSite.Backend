using InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.InsuranceCorps
{
    public class GetInuranceCorpsRequest : BaseExternalApiRequest<List<GetInsuranceCorpsResponse>>, ICustomFilterableRequest<GetInsuranceCorpsResponse>
    {
        public Func<GetInsuranceCorpsResponse, bool>? CustomFilter { get; set; }
    }
}
