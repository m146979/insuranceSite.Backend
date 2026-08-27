using System.Text.Json.Serialization;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.BimegozarCodes
{
    /// <summary>
    /// One record of the BimeApi party inquiry response
    /// (PartyInquiryResponseDto from common/parties/inquiry-by-unique-identifier).
    /// </summary>
    public class PartyInquiryByUniqueIdentifierResponse
    {
        /// <summary>کد رایانه شخص</summary>
        [JsonPropertyName("id")]
        public int? Id { get; set; }

        [JsonPropertyName("partyId")]
        public int? PartyId { get; set; }

        [JsonPropertyName("nationalCode")]
        public string? NationalCode { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("lastName")]
        public string? LastName { get; set; }

        [JsonPropertyName("birthYear")]
        public short? BirthYear { get; set; }

        [JsonPropertyName("birthMonth")]
        public byte? BirthMonth { get; set; }

        [JsonPropertyName("birthDay")]
        public byte? BirthDay { get; set; }
    }
}
