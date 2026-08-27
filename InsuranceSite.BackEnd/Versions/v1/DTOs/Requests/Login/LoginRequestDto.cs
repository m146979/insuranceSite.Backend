using InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.UserDto;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.Login
{
    public class LoginRequestDto
    {
        [Required(ErrorMessage = "نام کاربری ضروری میباشد")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "رمز عبور ضروری میباشد")]
        public string Password { get; set; } = null!;

        /// <summary>
        /// Optional. The backend (AppTokenBackgroundService) acquires the app token
        /// using its own credentials and stamps it onto the request before calling
        /// the upstream authentication service. Frontend should not send this.
        /// </summary>
        public string? AppToken { get; set; }

        public bool? IsPersistent { get; set; }

        public UserDataDto? UserData { get; set; }

        public string? EndUserIP { get; set; } = string.Empty;
        public string? UserAgent { get; set; } = string.Empty;
        public string? EndUserAgent { get; set; } = string.Empty;
    }
}

