namespace InsuranceSite.BackEnd.Common.Messages
{
    public static class HttpErrorMessages
    {
        public const string BadRequest = "درخواست نادرست";
        public const string Unauthorized = "دسترسی غیرمجاز";
        public const string Forbidden = "عدم دسترسی";
        public const string NotFound = "صفحه مورد نظر یافت نشد";
        public const string InternalServerError = "خطای داخلی سرور";
        public const string NotImplemented = "پشتیبانی نشده";
        public const string BadGateway = "درگاه نامعتبر";
        public const string ServiceUnavailable = "سرویس در دسترس نیست";
    }
}
