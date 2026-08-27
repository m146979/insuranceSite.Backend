using System.Text.Json.Serialization;
using System.Collections.ObjectModel;

namespace InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.Authentication.BimegozarCodes
{
    /// <summary>
    /// Aggregated response for GET /api/v{version}/customer/my-bimegozar-codes
    /// </summary>
    public class MyBimegozarCodesResponse
    {
        [JsonPropertyName("bimegozarCodes")]
        public Collection<BimegozarCodeOption> BimegozarCodes { get; } = new();
    }

    public class BimegozarCodeOption
    {
        /// <summary>کد رایانه بیمه گذار (string so leading zeros / length are preserved)</summary>
        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        /// <summary>تاریخ تولد قالب‌بندی‌شده شمسی، مثل ۱۳۶۰/۰۲/۱۲</summary>
        [JsonPropertyName("birthDate")]
        public string? BirthDate { get; set; }

        [JsonPropertyName("fullName")]
        public string? FullName { get; set; }
    }
}
