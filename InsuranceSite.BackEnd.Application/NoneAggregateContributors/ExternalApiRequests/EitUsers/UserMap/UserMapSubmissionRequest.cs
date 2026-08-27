using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers.UserMap;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers.UserMap
{
    public class UserMapSubmissionRequest : BaseExternalApiRequest<UserMapSubmissionResponse>
    {
        [BodyParam]
        public int APIUserId { get; set; }
        [BodyParam]
        public short ProviderId { get; set; }
        [BodyParam]
        public required string ProviderUserName { get; set; }
        [BodyParam]
        public required string ProviderPassword { get; set; }
        [BodyParam]
        public byte? IsActive { get; set; } = 1;
    }
}
