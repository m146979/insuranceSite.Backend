using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Login;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Login;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Login;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Login;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.Login
{
    internal sealed class AppLoginProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<AppLoginRequestDto, AppLoginRequest>().TwoWays();
            config.NewConfig<AppLoginResponseDto, AppLoginResponse>().TwoWays();
        }
    }
}
