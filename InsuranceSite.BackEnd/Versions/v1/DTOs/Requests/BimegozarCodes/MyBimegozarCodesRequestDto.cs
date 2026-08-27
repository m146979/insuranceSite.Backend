using System.ComponentModel.DataAnnotations;

namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.BimegozarCodes
{
    /// <summary>
    /// Query params for GET /api/v{version}/customer/my-bimegozar-codes.
    /// NationalCode + birth date (Shamsi) of the logged-in user.
    /// </summary>
    public class MyBimegozarCodesRequestDto
    {
        [Required(ErrorMessage = "کد ملی الزامی است")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "کد ملی باید دقیقاً ۱۰ رقم باشد")]
        public string NationalCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "سال تولد الزامی است")]
        [Range(1300, 1500, ErrorMessage = "سال تولد نامعتبر است")]
        public short BirthYear { get; set; }

        [Required(ErrorMessage = "ماه تولد الزامی است")]
        [Range(1, 12, ErrorMessage = "ماه تولد نامعتبر است")]
        public byte BirthMonth { get; set; }

        [Required(ErrorMessage = "روز تولد الزامی است")]
        [Range(1, 31, ErrorMessage = "روز تولد نامعتبر است")]
        public byte BirthDay { get; set; }
    }
}

