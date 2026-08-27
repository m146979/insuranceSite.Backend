
using InsuranceSite.BackEnd.Application.Models;
using InsuranceSite.BackEnd.Application.Services.Authentication;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;


namespace InsuranceSite.BackEnd.Infrastructure.Services.Authentication
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string UserId =>
            _httpContextAccessor.HttpContext?.User?.FindFirst("sub")?.Value
            ?? _httpContextAccessor.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? string.Empty;

        public int CorpId
        {
            get
            {
                var corpIdStr = _httpContextAccessor.HttpContext?.User?.FindFirst("corpId")?.Value;
                return int.TryParse(corpIdStr, out var corpId) ? corpId : 0;
            }
        }

        public int? CurrentSessionId
        {
            get
            {
                var sessionIdStr = _httpContextAccessor.HttpContext?.User?.FindFirst("session_id")?.Value;
                return int.TryParse(sessionIdStr, out var sessionId) ? sessionId : null;
            }
        }

        public bool IsFanavaaranUser => CorpId == 0;

        public CurrentUserDto User
        {
            get
            {
                var principal = _httpContextAccessor.HttpContext?.User;
                var roles = principal?.Claims
                    .Where(c => c.Type == ClaimTypes.Role || c.Type == "role")
                    .Select(c => c.Value)
                    .Distinct()
                    .ToList() ?? [];

                var user = new CurrentUserDto
                {
                    Uid = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty,
                };
                foreach (var r in roles)
                    user.Role.Add(r);
                return user;
            }
        }

        public bool HasRole(string roleName) =>
            _httpContextAccessor.HttpContext?.User?.IsInRole(roleName) ?? false;
    }
}
