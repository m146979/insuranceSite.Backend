

using InsuranceSite.BackEnd.Application.Services.Authentication;

namespace InsuranceSite.BackEnd.Infrastructure.DelegatingHandlers.HttpClient
{
    public class EitHttpClientHeaderHandler : DelegatingHandler
    {
        private readonly RequestHeaderContext _request;

        public EitHttpClientHeaderHandler(RequestHeaderContext request)
        {
            _request = request;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (_request.Headers.TryGetValue("authenticationToken", out var authToken)
                && !string.IsNullOrEmpty(authToken))
            {
                ArgumentNullException.ThrowIfNull(request);
                request.Headers.TryAddWithoutValidation("authenticationToken", authToken);
            }

            if (_request.Headers.TryGetValue("appToken", out var appToken)
                && !string.IsNullOrEmpty(appToken))
            {
                request.Headers.TryAddWithoutValidation("appToken", appToken);
            }

            if (_request.Headers.TryGetValue("corpId", out var corpIdStr)
                && !string.IsNullOrEmpty(corpIdStr))
            {
                request.Headers.TryAddWithoutValidation("corpId", corpIdStr);
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}