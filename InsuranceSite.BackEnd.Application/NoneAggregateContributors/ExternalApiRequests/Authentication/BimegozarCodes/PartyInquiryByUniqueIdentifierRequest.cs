using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Base;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.BimegozarCodes;
using InsuranceSite.BackEnd.Infrastructure.Annotations;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Authentication.BimegozarCodes
{
    /// <summary>
    /// GET {ApiManager}/Api/BimeApi/final/common/parties/inquiry-by-unique-identifier
    /// Resolves the person (party) from national code + birth date.
    /// </summary>
    public class PartyInquiryByUniqueIdentifierRequest : BaseExternalApiRequest<List<PartyInquiryByUniqueIdentifierResponse>>
    {
        [QueryStringParam]
        public string? NationalCode { get; set; }

        [QueryStringParam]
        public short? BirthYear { get; set; }

        [QueryStringParam]
        public byte? BirthMonth { get; set; }

        [QueryStringParam]
        public byte? BirthDay { get; set; }
    }
}
