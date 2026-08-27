using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Base;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers
{
    internal class CreateUserRequestDto : BaseRequestDto
    {
        public required string UserName { get; set; }
        public required string Password { get; set; }
        public required string RePassword { get; set; }
        public required byte AppId { get; set; }
    }
}

