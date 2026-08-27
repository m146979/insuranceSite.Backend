
namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers.UserMap
{
internal class UserMapSubmissionRequestDto
{
    public int APIUserId { get; set; }
    public short? ProviderId { get; set; }
    public required string ProviderUserName { get; set; }
    public required string ProviderPassword { get; set; }
}
}
