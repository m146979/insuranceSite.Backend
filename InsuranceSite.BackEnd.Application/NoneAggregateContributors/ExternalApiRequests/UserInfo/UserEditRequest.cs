using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.UserInfo;
using InsuranceSite.BackEnd.Infrastructure.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.UserInfo
{
    public class UserEditRequest : BaseExternalApiRequest<UserEditResponse>
    {
        [BodyParam]
        public required string UserName { get; set; }
        [BodyParam]
        public string CellphoneNumber { get; set; } = string.Empty;
        [BodyParam]
        public string EmailAddress { get; set; } = string.Empty;
    }
}
