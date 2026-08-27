using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.App;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist.App;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseInfo.App;
using Mapster;

namespace InsuranceSite.BackEnd.Application.Common.Profiles.BaseInfo
{
    internal sealed class AppProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<ProviderAppBaseInfoResponse, ProviderAppResponseDto>();
            config.NewConfig<ClientAppDetailResponse, ClientAppDetailResponseDto>();
        }
    }
}
