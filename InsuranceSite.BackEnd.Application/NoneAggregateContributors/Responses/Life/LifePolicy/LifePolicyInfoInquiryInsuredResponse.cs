using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Life.LifePolicy
{
    public class LifePolicyInfoInquiryInsuredResponse : BaseResponse
    {
        public int PolicyId { get; set; }
        public decimal CapitalChangePercent { get; set; }
        public decimal PrmChangePercent { get; set; }
        public decimal MainCapital { get; set; }
        public Collection<LifePolicyInfoInquiryInsuredPersonResponse> InsuredPeople { get; } = new();
        public short PolicyStatus { get; set; }
    }
    public class LifePolicyInfoInquiryInsuredPersonResponse
    {
        public int InsuredPersonId { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
    }
}
