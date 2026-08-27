using Microsoft.AspNetCore.Http;

namespace InsuranceSite.BackEnd.Common.Utilities.Web
{
    public interface IRequestBodyReader
    {
        Task<string> ReadBodyAsync(HttpContext context);
        bool ShouldCaptureBody(string path);
    }
}