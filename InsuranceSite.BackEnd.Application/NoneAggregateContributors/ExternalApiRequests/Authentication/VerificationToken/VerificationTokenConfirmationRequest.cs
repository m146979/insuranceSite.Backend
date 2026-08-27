using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.VerificationToken;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.VerificationToken
{
    public class VerificationTokenConfirmationRequest : BaseExternalApiRequest<VerificationTokenConfirmationResponse>
    {
        [BodyParam]
        public required string UserName { get; set; }

        [BodyParam]
        public required string Token { get; set; }
    }
}
