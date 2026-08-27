using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;

using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using InsuranceSite.BackEnd.Application.Services.Authentication.Interfaces;


namespace InsuranceSite.BackEnd.Application.Services.Authentication
{
    public class RequestHeaderContext : IAuthHeadersAccessor
    {
        private readonly IServiceJobTokenProvider? _serviceJobToken;
        private readonly IAppTokenProvider? _appToken;

        public RequestHeaderContext() { }

        public RequestHeaderContext(
            IConfiguration configuration,
            IServiceJobTokenProvider serviceJobToken,
            IAppTokenProvider appToken)
        {
            _serviceJobToken = serviceJobToken;
            _appToken = appToken;
        }

        public IDictionary<string, string> Headers { get; private set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Per-request cache so contract id is resolved once per HTTP request.</summary>
        public string? CachedContractId { get; set; }

        public string? GetAuthenticationToken()
        {
            if (Headers.TryGetValue("authenticationToken", out var value) && !string.IsNullOrEmpty(value))
                return value;

            return _serviceJobToken?.GetToken();
        }

        public string? GetAppToken()
        {
            if (Headers.TryGetValue("appToken", out var value) && !string.IsNullOrEmpty(value))
                return value;

            return _appToken?.GetToken();
        }

        public string? GetCorpId()
        {
            return Headers.TryGetValue("corpId", out var value) ? value : null;
        }

        public Task<string?> GetContractId()
        {
            var contractId = CachedContractId ?? (Headers.TryGetValue("contractId", out var value) ? value : null);
            return Task.FromResult(contractId);
        }

        public void SetAuthenticationToken(string token) => AddOrUpdateHeader("authenticationToken", token);

        public void SetAppToken(string token) => AddOrUpdateHeader("appToken", token);

        public void SetCorpId(string corpId) => AddOrUpdateHeader("corpId", corpId);
        public void SetHeaders(IDictionary<string, string> headers)
        {
            Headers = headers ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        public void AddOrUpdateHeader(string key, string value)
        {
            if (string.IsNullOrEmpty(key) || value == null) return;

            if (Headers.ContainsKey(key))
                Headers[key] = value;
            else
                Headers.Add(key, value);
        }

        public string GetHeaderValueOrDefault(string key, string defaultValue = "")
        {
            return Headers.TryGetValue(key, out var value) ? value : defaultValue!;
        }
    }
    public static class RequestHeaderContextExtensions
    {
        public static void AddUserToContext(this RequestHeaderContext requestContext,
                                            IConfiguration configuration,
                                            HttpContext httpContext,
                                            string token,
                                            IMemoryCache cache)
        {
            ArgumentNullException.ThrowIfNull(configuration);
            if (string.IsNullOrEmpty(token)) return;

            var handler = new JwtSecurityTokenHandler();
            var parameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = configuration["JwtSettings:Issuer"],
                ValidateAudience = true,
                ValidAudience = configuration["JwtSettings:Audience"],
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Secret"]!)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(1)
            };

            var principal = handler.ValidateToken(token, parameters, out _);
            var username = principal.Claims.FirstOrDefault(claim => claim.Type == JwtRegisteredClaimNames.UniqueName)?.Value;

            if (!string.IsNullOrEmpty(username))
            {
                var authToken = cache.Get<string>($"auth:{username}");
                var appToken = cache.Get<string>($"app:{username}");

                if (!string.IsNullOrEmpty(authToken))
                {
                    ArgumentNullException.ThrowIfNull(httpContext);
                    ArgumentNullException.ThrowIfNull(requestContext);
                    httpContext.Request.Headers.TryAdd("authenticationToken", authToken);
                    requestContext.AddOrUpdateHeader("authenticationToken", authToken);
                }

                if (!string.IsNullOrEmpty(appToken))
                {
                    httpContext.Request.Headers.TryAdd("appToken", appToken);
                    requestContext.AddOrUpdateHeader("appToken", appToken);
                }

                requestContext.AddOrUpdateHeader("username", username);
            }
        }
    }

}
