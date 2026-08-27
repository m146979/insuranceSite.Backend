using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.App;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.App
{
    public class EditClientAppRequest : BaseExternalApiRequest<ClientAppDetailResponse>
    {
        [UrlParam]
        public int AppId { get; set; }
        [BodyParam]
        public string Secret { get; set; } = string.Empty;
    }
}
