using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers.UserMap;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers.UserMap
{
    public class UserMapUpdateRequest : BaseExternalApiRequest<UserMapUpdateResponse>
    {
        [UrlParam]
        public int UserMapId { get; set; }
        [BodyParam]
        public string ProviderPassword { get; set; } = string.Empty;
        [BodyParam]
        public byte? IsActive { get; set; }
    }
}
