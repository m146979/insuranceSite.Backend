using System.ComponentModel.DataAnnotations;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Login
{
    internal class AppLoginRequestDto
    {
        [Required(ErrorMessage = "Ø¹Ù†ÙˆØ§Ù† Ø¨Ø±Ù†Ø§Ù…Ù‡ Ú©Ø§Ø±Ø¨Ø±Ø¯ÛŒ Ø¶Ø±ÙˆØ±ÛŒ Ø§Ø³Øª")]
        public string AppName { get; set; } = null!;

        [Required(ErrorMessage = "Ø±Ù…Ø² Ø¨Ø±Ù†Ø§Ù…Ù‡ Ú©Ø§Ø±Ø¨Ø±Ø¯ÛŒ Ø¶Ø±ÙˆØ±ÛŒ Ø§Ø³Øª")]
        public string Secret { get; set; } = null!;
    }
}

