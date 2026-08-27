using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.PreAuth;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Health;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Health.PreAuth;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.Health.PreAuth
{
    internal sealed class PreAuthProfiles : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<PreAuthCountRequestDto, PreAuthCountRequest>().TwoWays();
            config.NewConfig<PreAuthCountResponseDto, PreAuthCountResponse>().TwoWays();
        }
    }
}
