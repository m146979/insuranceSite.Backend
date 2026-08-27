
namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Login
{
    public class LoginResponse : BaseResponse
    {
        public string AuthenticationToken { get; set; } = string.Empty;
        public string NeedChangePassword { get; set; } = string.Empty;
        public string FarsiName { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
    }

}
