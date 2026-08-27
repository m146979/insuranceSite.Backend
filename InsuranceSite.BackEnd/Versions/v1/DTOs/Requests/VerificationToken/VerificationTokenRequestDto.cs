using System.ComponentModel.DataAnnotations;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.VerificationToken
{
    public class VerificationTokenRequestDto
    {
        [Required(ErrorMessage = "Username is required")]
        public required string UserName { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        public required string CellPhoneNumber { get; set; }
    }
}

