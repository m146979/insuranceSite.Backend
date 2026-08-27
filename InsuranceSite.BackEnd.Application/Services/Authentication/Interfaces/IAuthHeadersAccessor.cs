using System.Threading.Tasks;

namespace InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces
{
    public interface IAuthHeadersAccessor
    {
        string? GetAuthenticationToken();
        string? GetAppToken();
        string? GetCorpId();
        Task<string?> GetContractId();
        void SetAuthenticationToken(string token);
        void SetAppToken(string token);
        void SetCorpId(string corpId);
    }
}
