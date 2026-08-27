namespace InsuranceSite.BackEnd.Common.Messages
{
    public static class CommonMessages
    {
        public const string SomethingWasWrongDuringLoginProcess = "خطایی در فرایند لاگین رخ داده است";
        public const string SomeErrorHappenedDuringUserDataSubmission = "خطای هنگام ثبت اطلاعات کاربری رخ داد";
        public const string JwtTokenWasntValid = "توکن کاربر معتبر نمیباشد مجددا وارد شوید";
        public const string ErrorOccuredWhileGettingDataFromServer = "خطایی هنگام دریافت اطلاعات از سرور رخ داد";
        public const string EntityNotFoundExceptionMessage = "{0} یافت نشد";
        public const string InputPersianDateIsNotValid = "{0} تاریخ ورودی صحیح نمیباشد";
        public const string InputPersianDateMustBeLesserThanCurrentDate = "تاریخ ورودی باید کوچکتر از تاریخ جاری باشد";
        public const string DuplicateReportRequestError = "درخواست تکراری است";
        public const string UserNotFoundOnInsuranceCorp = "کاربر مورد نظر در شرکت بیمه یافت نشد";
        public const string NoEitUsersFound = "کاربری در شرکت بیمه یافت نشد";

        public const string UserNotFound = "کاربر در شرکت بیمه یافت نشد";
        public const string UserNameAndPhoneNumberAreRequired = "نام کاربری و  شماره همراه اجباری هستند";
        public const string OtpVerificationFailed = "تایید پسورد یکبار مصرف با خطا مواجه شد";

        public const string PhoneNumberIsNotValid = "شماره همراه صحیح نمی باشد";
        public const string EmailAddressIsNotValid = "آدرس ایمیل وارد شده صحیح نمی باشد";

        public const string OtpIsNotValid = "کد تایید صحیح نیست یا منقضی شده است";
        public const string CorsOriginsMustBeConfiguredForProduction = "مبداهای CORS باید برای محیط عملیاتی (Production) پیکربندی شوند";
        public const string UserNotFoundWithUsername = "کاربر '{0}' یافت نشد";
        public const string UsernameCannotBeNullOrEmpty = "نام کاربری نمی\u200Cتواند خالی یا تهی باشد";
        public const string FailedToCreateUser = "ایجاد کاربر با خطا مواجه شد: {0}";
        public const string AuthenticationTokenCannotBeNullOrEmpty = "توکن احراز هویت نمی\u200Cتواند خالی یا تهی باشد";
        public const string FailedToCreateUserRole = "ایجاد نقش کاربر با خطا مواجه شد: {0}";
        public const string FailedToAddUserRoleToUser = "افزودن نقش کاربر به کاربر با خطا مواجه شد: {0}";
        public const string UserInformationNotFoundInSystem = "اطلاعات کاربر در سیستم موجود نیست";
        public const string InvalidIntervalType = "نوع بازه زمانی نامعتبر است: {0}";
        public const string CorpListCannotBeNullOrEmpty = "لیست شرکت\u200Cها نمی\u200Cتواند خالی یا تهی باشد";
        public const string FromCreateTimeMustBeSpecified = "شروع زمان ایجاد باید مشخص شود";
        public const string ToCreateTimeMustBeSpecified = "پایان زمان ایجاد باید مشخص شود";
        public const string IntervalMustBeSpecified = "بازه زمانی باید مشخص شود";
        public const string IntervalTypeMustBeSpecified = "نوع بازه زمانی باید مشخص شود";
        public const string FromCreateTimeMustBeEarlierThanToCreateTime = "شروع زمان ایجاد باید قبل از پایان زمان ایجاد باشد";
        public const string IntervalMustBePositiveNumber = "بازه زمانی باید یک عدد مثبت باشد";
        public const string IntervalTypeMustBeBetween0And2 = "نوع بازه زمانی باید بین ۰ و ۲ باشد";

        public const string MissingJwtSecret = "کلید مخفی JWT موجود نیست";
        public const string MissingJwtIssuer = "صادرکننده JWT موجود نیست";
        public const string MissingJwtAudience = "دریافت\u200Cکننده JWT موجود نیست";

        public const string UnsupportedReportCode = "کد گزارش پشتیبانی نمی\u200Cشود";
        public const string SettingNameIsRequired = "نام تنظیم ضروری است";
        public const string SettingValueIsRequired = "مقدار تنظیم ضروری است";

        public const string NameIsRequired = "نام ضروری است";
        public const string ApiUrlIsRequired = "فیلد apiUrl ضروری می\u200Cباشد";
        public const string LoginFailedWhileRunningJobService = "ورود به سیستم هنگام اجرای jobService با خطا مواجه شد";
        public const string JobServiceUsernameWasNull = "نام کاربری jobService خالی است";
        // These two constants are user-facing Persian status messages for the background job-service login flow.
        // They contain the word "password"/"رمز عبور" as display text only; no credential value is ever stored here.
        public const string JobServicePasswordWasNull = "رمز عبور jobService خالی است";
        public const string HangfireConnectionStringMissing = "رشته اتصال Hangfire در پیکربندی موجود نیست";
        public const string FailedToParseJobStartTime = "تجزیه زمان شروع کار با خطا مواجه شد";
        public const string ReportCodeIsInvalid = "کد گزارش به درستی وارد نشده است";
        public const string CacheKeyCannotBeNullOrEmpty = "کلید cache نمی\u200Cتواند خالی باشد";
        public const string InvalidProduct = "محصول نامعتبر است";
        public const string InvalidReportConfiguration = "پیکربندی گزارش نامعتبر است";
        public const string HexStringWasNull = "رشته Hex خالی است";
        public const string InputLengthMustBeMultipleOf2 = "طول ورودی باید مضربی از ۲ باشد";
        public const string DecryptionEngineInitializationFailed = "رمزگشایی قابل مقداردهی اولیه نبود";
        public const string TooManyRequestsRejection = "تعداد درخواست های شما بیش از حد مجاز است. لطفا لحظاتی دیگر دوباره تلاش کنید.";
        public const string ApiManagerUrlConfigurationNotFound = "تنظیمات apimanager یافت نشد";













    }
}
