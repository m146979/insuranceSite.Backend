using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Life.LifePolicy;
using InsuranceSite.BackEnd.Infrastructure.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Life.LifePolicy
{
    public class LifePolicyInfoInquiryInsuredRequest : BaseExternalApiRequest<LifePolicyInfoInquiryInsuredResponse>
    {
        public LifePolicyInfoInquiryInsuredRequest()
        {   
        }
        [UrlParam]
        public int PolicyId { get; set; }
        [QueryStringParam]
        public int CustomerId { get; set; }

    }
}
