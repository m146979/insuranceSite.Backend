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
    public class HealthCareFacilityUsersRequest : BaseExternalApiRequest<List<HealthCareFacilityUserResponse>>
    {
        public HealthCareFacilityUsersRequest(int corpId, int mCId)
        {
            this.CorpId = corpId;
            this.MCId = mCId;
        }

        [UrlParam]
        public new int CorpId { get; set; }
        [UrlParam]
        public int MCId { get; set; }
    }
}
