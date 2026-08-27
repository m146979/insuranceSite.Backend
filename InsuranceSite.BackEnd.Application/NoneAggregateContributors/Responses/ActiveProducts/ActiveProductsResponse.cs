namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.ActiveProducts
{
    public class ActiveProductsResponse : BaseResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public short ApiManagerProductId { get; set; }
    }
}
