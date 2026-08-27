using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseInfo.Product
{
    internal class ProductsBaseInfoResponseDto : BaseResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Status { get; set; }
    }
}

