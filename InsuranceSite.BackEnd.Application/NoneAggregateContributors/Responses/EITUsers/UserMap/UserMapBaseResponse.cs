namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers.UserMap
{
    public class UserMapBaseResponse : BaseResponse
    {
        public int Id { get; set; }
        public int APIUserId { get; set; }
        public short ProviderId { get; set; }
        public string ProviderUserName { get; set; } = string.Empty;
        public string ProviderUserPassword { get; set; } = string.Empty;
        public byte IsActive { get; set; }
    }
}
