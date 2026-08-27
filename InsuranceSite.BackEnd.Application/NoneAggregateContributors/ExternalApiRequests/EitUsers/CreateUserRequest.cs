using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers
{
    public class CreateUserRequest : BaseExternalApiRequest<CreateUserResponse>
    {
        [BodyParam]
        public required string UserName { get; set; }

        [BodyParam]
        public required string UserPassword { get; set; }

        [BodyParam]
        public required string RePassword { get; set; }

        [BodyParam]
        public required byte AppId { get; set; }
    }
}
