using System.ComponentModel.DataAnnotations;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.CustomerPoliciesInquiry
{
    public class CustomerPoliciesInquiryRequestDto
    {
        public int? CustomerId { get; set; }

        public string? NationalCode { get; set; }

        public string? CompanyCode { get; set; }
    }
}

