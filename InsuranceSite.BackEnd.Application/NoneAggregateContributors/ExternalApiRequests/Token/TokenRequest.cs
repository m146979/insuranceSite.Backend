using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Token;
using MediatR;
using System.Collections.ObjectModel;


namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Token
{
    public class TokenRequest : IRequest<TokenResponse>
    {
        public string AuthenticationToken { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public string AppToken { get; set; } = null!;
        public int? CorpId { get; set; }
        public Collection<int> Features { get; } = [];
        public int? CurrentSessionId { get; set; }
        public Collection<string> Roles { get; } = [];
    }

}