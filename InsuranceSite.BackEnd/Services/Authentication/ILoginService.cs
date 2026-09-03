using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Login;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Services.Authentication
{
    public interface ILoginService
    {
        Task<IActionResult> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken);
    }

}
