using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BaseResponses;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.EitUsers
{
    internal class CorpUserInfoResponseDto : CorpUserResponseDto
    {
        public new int DeveloperCorp { get; set; }
        public string DeveloperCorpName { get; set; } = null!;
        public string? Email { get; set; }
        public int Id { get; set; }
        public int? UserKindId { get; set; }
        public string? UserKindName { get; set; }
    }

    internal class CorpUserResponseDto : BaseResponseDto
    {
        public int AppInfoId { get; set; }
        public string AppInfoName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? MobileNo { get; set; }
        public int DeveloperCorp { get; set; }
        public string CorpName { get; set; } = string.Empty;
    }
}

