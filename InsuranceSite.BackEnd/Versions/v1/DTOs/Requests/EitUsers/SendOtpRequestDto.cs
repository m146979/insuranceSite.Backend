namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers
{
    public class SendOtpRequestDto
    {
        public required string UserName { get; set; }
        public required string CellPhoneNumber { get; set; }
    }
}

