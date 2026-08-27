using System.Collections.ObjectModel;


namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.UserDto
{
    public class UserDataDto
    {

        public string? DisplayName { get; set; }
        public string? PhotoURL { get; set; }
        public string? UserName { get; set; }
        public Collection<string> Shortcuts { get; } = new();
        public string? LoginRedirectUrl { get; set; }
        public string? UserId { get; set; }


    }
}

