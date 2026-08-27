using Microsoft.AspNetCore.Http;

namespace InsuranceSite.BackEnd.Common.Utilities.Web
{
    public interface ITokenExtractor
    {
        bool TryExtractToken(HttpContext context, out string token);
        void ExtractTokenDetails(string token, out string authToken, out string appToken, out string corpId, out string userName);
    }
}