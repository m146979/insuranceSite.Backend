using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Base;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers
{
    internal class CoveredUserMobileNoRequestDto : BaseRequestDto
    {
        public required string Username { get; set; }

    }
}

