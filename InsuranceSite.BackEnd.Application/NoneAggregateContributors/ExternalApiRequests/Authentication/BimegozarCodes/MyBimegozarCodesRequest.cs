using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.BimegozarCodes;
using MediatR;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.BimegozarCodes
{
    /// <summary>
    /// Aggregated request: resolves the caller's own customer code(s) from BimeApi.
    /// NationalCode + birth date come from the authenticated user's profile.
    /// </summary>
    public class MyBimegozarCodesRequest : BaseExternalApiRequest<MyBimegozarCodesResponse>
    {
        public required PartyInquiryByUniqueIdentifierRequest PartyInquiry { get; set; }
    }
}
