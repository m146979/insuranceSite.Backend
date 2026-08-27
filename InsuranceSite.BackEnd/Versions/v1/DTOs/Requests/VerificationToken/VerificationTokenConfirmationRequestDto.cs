using System.ComponentModel.DataAnnotations;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.VerificationToken
{
    public class VerificationTokenConfirmationRequestDto
    {
        [Required(ErrorMessage = "Username is required")]
        public required string UserName { get; set; }

        [Required(ErrorMessage = "Token is required")]
        public required string Token { get; set; }
    }
}

