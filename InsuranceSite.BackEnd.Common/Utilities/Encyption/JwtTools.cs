using InsuranceSite.BackEnd.Common.Utilities.Converters;
using Microsoft.Extensions.Configuration;


using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.Linq;


namespace InsuranceSite.BackEnd.Common.Utilities.Converters
{
    public static class JwtTools
    {
        public static void ExtractJwtParams(
            IConfiguration configuration,
            string token,
            out string authToken,
            out string appToken,
            out string corpId,
            out string userName)
        {
            ArgumentNullException.ThrowIfNull(configuration);
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtSettings = configuration.GetSection("JwtSettings");
            var key = Encoding.ASCII.GetBytes(jwtSettings["Secret"]!);
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];

            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = issuer,
                ValidateAudience = true,
                ValidAudience = audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;

            authToken = EncryptionTools.DecryptData(jwtToken.Claims.First(x => x.Type == "authToken").Value);
            appToken = EncryptionTools.DecryptData(jwtToken.Claims.First(x => x.Type == "appToken").Value);
            corpId = jwtToken.Claims.First(x => x.Type == "corpId").Value;
            userName = jwtToken.Claims.First(x => x.Type == "username").Value;
        }
    }
}