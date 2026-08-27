using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Token;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Token;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Token;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Token;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.Token
{
    internal sealed class TokenProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<TokenRequestDto, TokenRequest>().TwoWays();
            config.NewConfig<TokenResponseDto, TokenResponse>().TwoWays();
            config.NewConfig<TokenValidationRequestDto, TokenValidationRequest>().TwoWays();
        }
    }
}
