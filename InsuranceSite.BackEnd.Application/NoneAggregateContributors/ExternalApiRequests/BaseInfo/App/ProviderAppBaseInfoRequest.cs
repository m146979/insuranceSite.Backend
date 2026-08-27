using InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist.App;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.App
{
    public class ProviderAppBaseInfoRequest
        : BaseExternalApiRequest<List<ProviderAppBaseInfoResponse>>,
          ICustomFilterableRequest<ProviderAppBaseInfoResponse>
    {
        public Func<ProviderAppBaseInfoResponse, bool>? CustomFilter { get; set; }
    }
}