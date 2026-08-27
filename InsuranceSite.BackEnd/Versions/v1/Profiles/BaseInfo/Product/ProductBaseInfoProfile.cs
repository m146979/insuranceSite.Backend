using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.Prodcuts;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseInfo.Product;
using Mapster;

namespace InsuranceSite.BackEnd.Versions.v1.Profiles.BaseInfo.Product
{
    internal sealed class ProductBaseInfoProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            ArgumentNullException.ThrowIfNull(config);
            config.NewConfig<ProductsBaseInfoResponseDto, ProductsBaseInfoResponse>().TwoWays();
        }
    }
}
