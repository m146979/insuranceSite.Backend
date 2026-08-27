using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.EitUsers
{
    public class CorpUserResponse : BaseResponse
    {
        public int AppInfoId { get; set; }
        public int DeveloperCorp { get; set; }
        public string? Email { get; set; }
        public int Id { get; set; }
        public byte IsActive { get; set; }
        public string? MobileNo { get; set; }
        public int UserId { get; set; }
        public int? UserKindId { get; set; }
        public string? UserKindName { get; set; }
        public string UserName { get; set; } = string.Empty;
    }
   
}
