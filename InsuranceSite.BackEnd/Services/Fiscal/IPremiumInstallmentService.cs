using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Fiscal.PremiumInstallment;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Services.Fiscal
{
    public interface IPremiumInstallmentService
    {
        Task<IActionResult> GetPremiumInstallmentsAsync(
            PremiumInstallmentListRequestDto request,
            CancellationToken cancellationToken);
    }
}

