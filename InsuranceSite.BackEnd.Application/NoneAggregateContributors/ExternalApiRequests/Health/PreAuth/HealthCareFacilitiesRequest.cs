using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Health.HealthCareFcility;
using InsuranceSite.BackEnd.Infrastructure.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth
{
    public  class HealthCareFacilitiesRequest: BaseExternalApiRequest<List<HealthCareFacilityResponse>>
    {
        public HealthCareFacilitiesRequest(int corpId)
        {
            this.CorpId = corpId;
        }
        [UrlParam]
        public new int CorpId {  get; set; }
    }
}
