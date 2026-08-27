using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Services.Fiscal
{
    internal interface IPolicyDebtorNoticeReportService
    {
        Task<IActionResult> GetDebtorNoticeInstallmentsReportAsync(
            int policyId,
            int customerId,
            int debtorNoticeId,
            CancellationToken cancellationToken);
    }
}

