
using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.UserDto;
using System.Collections.ObjectModel;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Token
{
    internal class UserDto
    {
        public string Uid { get; set; } = null!;
        public int CorpId { get; set; }
        public UserDataDto Data { get; set; } = null!;
        public Collection<string> Role { get; } = new();
        public byte NeedPasswordChange { get; set; }
    }
}

