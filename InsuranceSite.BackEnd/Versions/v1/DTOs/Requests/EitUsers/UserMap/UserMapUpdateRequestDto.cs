using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.EITUsers.UserMap;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers.UserMap
{
    internal class UserMapUpdateRequestDto 
    {
        public string ProviderPassword { get; set; } = string.Empty;
        public byte? IsActive { get; set; }
    }
}

