using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist.App;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseInfo.App;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.BaseInfo
{
    internal sealed class ProviderAppResponseProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<ProviderAppResponseDto, ProviderAppBaseInfoResponse>().TwoWays();
        }
    }
}
