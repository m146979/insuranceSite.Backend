namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Login
{
    public class ServiceJobLoginResponse : BaseResponse
    {
        public string AuthenticationToken { get; set; } = string.Empty;
    }
}
