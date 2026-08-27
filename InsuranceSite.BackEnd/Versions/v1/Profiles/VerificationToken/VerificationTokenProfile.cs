using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.VerificationToken;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.VerificationToken;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.VerificationToken;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.VerificationToken;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.VerificationToken
{
    internal sealed class VerificationTokenProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<VerificationTokenRequestDto, VerificationTokenRequest>();

            config.NewConfig<VerificationTokenConfirmationRequestDto, VerificationTokenConfirmationRequest>();

            config.NewConfig<VerificationTokenResponse, VerificationTokenResponseDto>();
            config.NewConfig<VerificationTokenConfirmationResponse, VerificationTokenConfirmationResponseDto>();
        }
    }
}

