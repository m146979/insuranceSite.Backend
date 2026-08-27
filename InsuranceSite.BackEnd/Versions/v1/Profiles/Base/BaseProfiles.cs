using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Base;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.Base
{
    internal sealed class BaseProfiles : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<BaseRequestDto, BaseExternalApiRequest>()
                .Ignore(dest => dest.ContractId)
                .TwoWays();

            config.NewConfig<BaseRequestDto, BaseExternalApiRequest<object>>()
                .Inherits<BaseRequestDto, BaseExternalApiRequest>();
        }
    }
}
