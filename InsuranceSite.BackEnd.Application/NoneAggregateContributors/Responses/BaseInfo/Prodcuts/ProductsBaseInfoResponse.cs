namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.BaseInfo.Prodcuts
{
    public class ProductsBaseInfoResponse : BaseResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Status { get; set; }
    }
}
