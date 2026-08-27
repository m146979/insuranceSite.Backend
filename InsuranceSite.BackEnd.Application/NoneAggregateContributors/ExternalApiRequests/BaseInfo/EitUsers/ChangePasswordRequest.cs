using InsuranceSite.BackEnd.Application.Common.Abstractions.CQRS;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.BaseInfo.EitUsers
{
    public class ChangePasswordRequest : BaseExternalApiRequest
    {
        [HeaderParam]
        public required string OldPassword { get; set; }
        [HeaderParam]
        public required string NewPassword { get; set; }

    }
}
