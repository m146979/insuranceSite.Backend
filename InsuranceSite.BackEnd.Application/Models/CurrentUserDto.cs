using System.Collections.ObjectModel;
namespace InsuranceSite.BackEnd.Application.Models
{

    public class CurrentUserDto
    {
        public string Uid { get; set; } = null!;
        public int CorpId { get; set; }
        public int? CurrentSessionId { get; set; }
        public Collection<string> Role { get; } = new();
        public CurrentUserDataDto Data { get; set; } = new();
    }



    public class CurrentUserDataDto
    {
        public string? DisplayName { get; set; }
        public string? PhotoURL { get; set; }
        public string? UserName { get; set; }
        public Collection<string> Shortcuts { get; } = new();
        public string? LoginRedirectUrl { get; set; }
        public string? UserId { get; set; }
    }
}
