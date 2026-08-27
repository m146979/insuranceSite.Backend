
namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers
{
    public class CreateUserResponse : BaseResponse
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string CellphoneNumber { get; set; } = null!;
        public string EmailAddress { get; set; } = null!;
        public byte AppId { get; set; }
    }
}
