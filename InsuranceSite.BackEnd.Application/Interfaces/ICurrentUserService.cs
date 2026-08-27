using InsuranceSite.BackEnd.Application.Models;

namespace InsuranceSite.BackEnd.Application.Services.Authentication
{
    public interface ICurrentUserService 
    {
        string UserId { get; }
        int CorpId { get; }
        int? CurrentSessionId { get; }
        bool IsFanavaaranUser { get; }
        CurrentUserDto User { get; }
        bool HasRole(string roleName);
    }
}
