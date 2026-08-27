using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseResponses;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.BaseProfiles
{
    internal sealed class BaseResponseProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<BaseResponseDto, BaseResponse>().TwoWays();
        }
    }
}
