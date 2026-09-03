using System.Collections.ObjectModel;

namespace InsuranceSite.BackEnd.Application.Models
{
    public class JwtSettings
    {
        public Collection<JwtKeySettings> Keys { get; } = [];
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int ExpiryMinutes { get; set; }
    }

    public class JwtKeySettings
    {
        public string Kid { get; set; } = string.Empty;
        public string Secret { get; set; } = string.Empty;
    }

}