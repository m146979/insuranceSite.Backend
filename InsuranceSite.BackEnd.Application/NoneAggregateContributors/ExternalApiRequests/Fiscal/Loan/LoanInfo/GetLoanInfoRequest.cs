using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Fiscal.Loan.LoanInfo;
using InsuranceSite.BackEnd.Infrastructure.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Fiscal.Loan.LoanInfo
{
    public class GetLoanInfoRequest : BaseExternalApiRequest<GetLoanInfoResponse>
    {
        [QueryStringParam]
        public int PolicyId { get; set; }
        [QueryStringParam]
        public short InsuranceLineId { get; set; }
        [QueryStringParam]
        public int CustomerId { get; set; }
        [QueryStringParam]
        public int PayerCustomerId { get; set; }
        [QueryStringParam]
        public string NationalCode { get; set; } = string.Empty;
        [QueryStringParam]
        public string CompanyCode { get; set; } = string.Empty;
    }
}
