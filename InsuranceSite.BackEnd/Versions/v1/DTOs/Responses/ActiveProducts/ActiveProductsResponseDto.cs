using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.ActiveProducts
{
    internal class ActiveProductsResponseDto : BaseResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

}

