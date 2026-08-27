using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.CustomerPoliciesInquiry;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceSite.BackEnd.Services.Authentication
{
    public interface ICustomerPoliciesInquiryService
    {
        Task<IActionResult> GetCustomerPoliciesAsync(CustomerPoliciesInquiryRequestDto request, CancellationToken cancellationToken);
    }
}

