using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers.UserMap;
using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseResponses;


namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.EitUsers.UserMap
{
    public class UserMapBaseResponseDto : BaseResponseDto
    {
        public int Id { get; set; }
        public int APIUserId { get; set; }
        public short ProviderId { get; set; }
        public string ProviderUserName { get; set; } = string.Empty;
        public string ProviderUserPassword { get; set; } = string.Empty;
        public byte IsActive { get; set; }
    }

}
