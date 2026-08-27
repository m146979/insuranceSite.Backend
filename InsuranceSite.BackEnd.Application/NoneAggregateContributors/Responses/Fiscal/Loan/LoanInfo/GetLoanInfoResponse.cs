using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Fiscal.Loan.LoanInfo
{
    public class GetLoanInfoResponse : BaseResponse
    {
        public string PayerCustomerFullName { get; set; } = string.Empty;
        public Collection<FiscalPolicyLoanInfoLoanDebtorNoticResponse> LoanDebtorNotices { get; } = new();
        public Collection<FiscalPolicyLoanInfoLoanResponse> Loans { get; } = new();
    }
    public class FiscalPolicyLoanInfoLoanDebtorNoticResponse
    {
        public int Id { get; set; }
        public short InstallmentYear { get; set; }
        public int LoanId { get; set; }
        public bool LoanInstallmentsPrintEnabled { get; set; }
        public short NotPaidInstallmentCount { get; set; }
        public string RegistrationDate { get; set; } = string.Empty;
    }
    public class FiscalPolicyLoanInfoLoanResponse
    {
        public int Id { get; set; }
        public bool LoanContractPrintEnabled { get; set; }
        public int LoanNo { get; set; }
    }
}
