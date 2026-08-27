using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;


namespace InsuranceSite.BackEnd.Common.Utilities.Web
{
    public class JwtTokenExtractor : ITokenExtractor
    {
        private readonly IConfiguration _configuration;

        public JwtTokenExtractor(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public bool TryExtractToken(HttpContext context, out string token)
        {
            ArgumentNullException.ThrowIfNull(context);
            token = string.Empty;

            if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader) || string.IsNullOrEmpty(authHeader))
                return false;

            var authHeaderValue = authHeader.ToString();
            if (!authHeaderValue.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                return false;

            token = authHeaderValue.Substring("Bearer ".Length).Trim();
            return !string.IsNullOrEmpty(token);
        }

        public void ExtractTokenDetails(string token, out string authToken, out string appToken, out string corpId, out string userName)
        {
            Common.Utilities.Converters.JwtTools.ExtractJwtParams(_configuration, token, out authToken, out appToken, out corpId, out userName);
        }
    }
}