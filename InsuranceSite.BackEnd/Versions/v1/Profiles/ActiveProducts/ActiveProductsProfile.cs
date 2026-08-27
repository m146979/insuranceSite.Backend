using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.ActiveProducts;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.ActiveProducts;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.ActiveProducts
{
    internal sealed class ActiveProductsProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<ActiveProductsResponseDto, ActiveProductsResponse>().TwoWays();
        }
    }
}
