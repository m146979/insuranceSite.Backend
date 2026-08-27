using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Base;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers
{
    internal class ChangePasswordRequestDto: BaseRequestDto
    {
        public required string OldPassword { get; set; }
        public required string NewPassword { get; set; }
    }
}



