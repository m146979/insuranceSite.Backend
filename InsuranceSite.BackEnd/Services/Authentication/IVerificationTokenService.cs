using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.VerificationToken;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Services.Authentication
{
    public interface IVerificationTokenService
    {
        Task<IActionResult> SendVerificationTokenAsync(VerificationTokenRequestDto request, CancellationToken cancellationToken);
        Task<IActionResult> ConfirmVerificationTokenAsync(VerificationTokenConfirmationRequestDto request, CancellationToken cancellationToken);
    }
}

