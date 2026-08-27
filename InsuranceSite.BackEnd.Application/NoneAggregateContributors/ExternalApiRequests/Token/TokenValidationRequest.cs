using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Token;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Token
{
    public class TokenValidationRequest : BaseExternalApiRequest<TokenValidationResponse>
    {
        public string Token { get; set; } = null!;
    }
}
