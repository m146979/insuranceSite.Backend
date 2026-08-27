using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.InsuranceCorps;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.InsuranceCorps
{
    internal sealed class GlobalInsuranceCorpsProfiles : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<GlobalInsuranceCorpsResponseDto, GlobalInsuranceCorpsResponse>().TwoWays();
            config.NewConfig<CorpApiVerDto, CorpApiVer>().TwoWays();
        }
    }
}
