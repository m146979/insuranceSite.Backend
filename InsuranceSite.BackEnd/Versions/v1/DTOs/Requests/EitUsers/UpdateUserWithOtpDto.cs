namespace InsuranceSite.BackEnd.Versions.v1.DTOs.Requests.EitUsers
{
    internal class UserUpdateWithOtpDto
    {
        public required string UserName { get; set; }

        public required string OtpCodeToVerify { get; set; }

        public UserUpdateInfo UpdateInfo { get; set; } = new UserUpdateInfo();
    }

    internal class UserUpdateInfo
    {
        public string CellphoneNumber { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
    }

}

