namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Login
{
    public class AppLoginResponse : BaseResponse
    {
        public string AppToken { get; set; } = null!;

        /// <summary>
        /// Optional: number of seconds until the token expires.
        /// When provided, <see cref="AppTokenBackgroundService"/> uses this value
        /// to schedule the next refresh; otherwise a default lifetime is assumed.
        /// </summary>
        public int? ExpiresIn { get; set; }
    }
}
