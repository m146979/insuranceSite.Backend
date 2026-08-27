using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Infrastructure.Annotations;
using System.Text.Json.Serialization;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.Otp
{
    public class SendPasswordRecoveryToUserRequest : BaseExternalApiRequest
    {
        [BodyParam]
        public required string UserName { get; set; }

        [BodyParam]
        public required string MobileNo { get; set; }


    }
}
