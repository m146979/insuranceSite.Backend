namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Responses.EitUsers
{
    internal class CreateUserResponseDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string CellphoneNumber { get; set; } = null!;
        public string EmailAddress { get; set; } = null!;
        public byte AppId { get; set; }
    }
}

