using Microsoft.AspNetCore.Http;
using System.Globalization;

namespace InsuranceSite.BackEnd.Application.Services.HttpClient
{
    public static class HttpRequestBuilder
    {
        public static Task<HttpRequestMessage> GetAuthenticatedRequest(AuthenticatedRequestParams requestParams)
        {
            ArgumentNullException.ThrowIfNull(requestParams);
            HttpRequestMessage request = new HttpRequestMessage(requestParams.Method, requestParams.Url);

            request.Headers.Add("authenticationToken", requestParams.HttpRequest.Headers["authenticationToken"].ToString());

            if (requestParams.CorpId.HasValue)
                request.Headers.Add("CorpId", requestParams.CorpId.Value.ToString(CultureInfo.InvariantCulture));

            if (requestParams.ContractId is not null)
                request.Headers.Add("ContractId", requestParams.ContractId.Value.ToString(CultureInfo.InvariantCulture));

            return Task.FromResult(request);
        }
    }
    public class AuthenticatedRequestParams
    {
        public string Url { get; set; } = null!;
        public HttpMethod Method { get; set; } = null!;
        public HttpRequest HttpRequest { get; set; } = null!;
        public int? CorpId { get; set; }
        public int? ContractId { get; set; }
        public int? Location { get; set; }
    }
}
