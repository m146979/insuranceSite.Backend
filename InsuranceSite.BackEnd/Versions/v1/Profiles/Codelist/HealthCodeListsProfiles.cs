using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Codelist.Health;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Codelist.Health;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Health;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Codelist;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.Codelist
{
    internal sealed class HealthCodeListsProfiles : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<HealthStatusResponseDto, HealthStatusesResponse>().TwoWays();
            config.NewConfig<HealthStatusRequestDto, HealthStatusesRequest>().TwoWays();
            config.NewConfig<IllnessTypeResponseDto, IllnessTypesResponse>().TwoWays();
            config.NewConfig<IllnessTypesRequestDto, IllnessTypesRequest>().TwoWays();
        }
    }
}
