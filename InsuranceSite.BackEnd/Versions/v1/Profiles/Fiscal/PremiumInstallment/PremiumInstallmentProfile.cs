using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Fiscal.PremiumInstallment;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Fiscal.PremiumInstallment;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Fiscal.PremiumInstallment;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Fiscal.PremiumInstallment;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.Fiscal.PremiumInstallment
{
    internal sealed class PremiumInstallmentProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<PremiumInstallmentListRequestDto, PremiumInstallmentListRequest>();

            config.NewConfig<PremiumInstallmentResponse, PremiumInstallmentResponseDto>();
        }
    }
}

