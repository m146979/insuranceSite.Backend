using System.IdentityModel.Tokens.Jwt;


namespace InsuranceSite.BackEnd.Services.Jwt
{
    internal sealed class JwtTokenService
    {
        private readonly JwtSecurityTokenHandler _tokenHandler = new();

        public bool ValidateToken(string token)
        {
            var jwtToken = _tokenHandler.ReadJwtToken(token);
            return jwtToken != null;
        }
    }

}
