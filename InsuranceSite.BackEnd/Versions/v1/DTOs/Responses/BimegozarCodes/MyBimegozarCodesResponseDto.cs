using System.Text.Json.Serialization;
using System.Collections.ObjectModel;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.BimegozarCodes
{
    internal class MyBimegozarCodesResponseDto
    {
        [JsonPropertyName("bimegozarCodes")]
        public Collection<BimegozarCodeOptionDto> BimegozarCodes { get; } = new();
    }

    internal class BimegozarCodeOptionDto
    {
        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        /// <summary>ØªØ§Ø±ÛŒØ® ØªÙˆÙ„Ø¯ Ù‚Ø§Ù„Ø¨â€ŒØ¨Ù†Ø¯ÛŒâ€ŒØ´Ø¯Ù‡ Ø´Ù…Ø³ÛŒØŒ Ù…Ø«Ù„ Û±Û³Û¶Û°/Û°Û²/Û±Û²</summary>
        [JsonPropertyName("birthDate")]
        public string? BirthDate { get; set; }

        [JsonPropertyName("fullName")]
        public string? FullName { get; set; }
    }
}

