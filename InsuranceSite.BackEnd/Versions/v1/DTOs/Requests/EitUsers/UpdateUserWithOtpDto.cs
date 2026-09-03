namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers
{
    public class UserUpdateWithOtpDto
    {
        public required string UserName { get; set; }

        public required string OtpCodeToVerify { get; set; }

        public UserUpdateInfo UpdateInfo { get; set; } = new UserUpdateInfo();
    }

    public class UserUpdateInfo
    {
        public string CellphoneNumber { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
    }

}

