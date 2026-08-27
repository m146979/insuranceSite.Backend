using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Token
{
    public class TokenVerificationRequest : BaseExternalApiRequest
    {
        public required string EitToken { get; set; }
    }
}
