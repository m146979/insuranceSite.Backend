using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.InsuranceCorps;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseInfo.Corp;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.BaseInfo.Corp
{
    internal sealed class CorpsResponseProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<CorpsResponseDto, GetInsuranceCorpsResponse>().TwoWays();
        }
    }
}
