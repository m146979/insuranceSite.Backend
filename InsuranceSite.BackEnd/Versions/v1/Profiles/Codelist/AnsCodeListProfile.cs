using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Codelist;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.Codelist
{
    internal sealed class AnsCodeListProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<AnsCodelistResponseDto, AnsCodelistResponse>().TwoWays();
        }
    }
}
