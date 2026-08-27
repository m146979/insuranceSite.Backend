using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Login;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Login
{
    public class LoginRequest : BaseExternalApiRequest<LoginResponse>
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string AppToken { get; set; } = null!;

        public string? EndUserIP { get; set; } = string.Empty;

        public string? UserAgent { get; set; } = string.Empty;

        public string? EndUserAgent { get; set; } = string.Empty;
    }
}
