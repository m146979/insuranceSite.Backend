using InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.Login;

namespace InsuranceSite.BackEnd.Services.Authentication
{
    public interface ITokenService
    {
        Task<(bool IsValid, string? UserName)> ValidateTokenAsync(string token);
        Task<LoginResponseDto?> GetCachedUserDtoAsync(string? userName);
    }

}
