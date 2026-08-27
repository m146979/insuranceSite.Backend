namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.UserInfo
{
    public class UserEditResponse : BaseResponse
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string CellphoneNumber { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;


    }
}
