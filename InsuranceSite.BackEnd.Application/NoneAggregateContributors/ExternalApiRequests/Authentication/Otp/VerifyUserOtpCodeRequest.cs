using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.Otp;
using InsuranceSite.BackEnd.Infrastructure.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.Otp
{
    public class VerifyUserOtpCodeRequest : BaseExternalApiRequest<VerifyUserOtpCodeResponse>
    {
        [BodyParam]
        public required string UserName { get; set; }
        [BodyParam]
        public required string OtpCodeToVerify { get; set; }
    }
}
