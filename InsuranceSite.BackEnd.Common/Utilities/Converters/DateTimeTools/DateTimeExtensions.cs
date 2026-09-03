using InsuranceSite.BackEnd.Common.Messages;
using System.Globalization;


namespace InsuranceSite.BackEnd.Common.Utilities.Converters.DateTimeTools
{
    public static class DateTimeExtensions
    {
        private static readonly PersianCalendar _persianCalendar = new PersianCalendar();
        public static string ToPersianDateTime(this DateTime dateTime)
        {
            string year = _persianCalendar.GetYear(dateTime).ToString(CultureInfo.InvariantCulture).PadLeft(2, '0');
            string month = _persianCalendar.GetMonth(dateTime).ToString(CultureInfo.InvariantCulture).PadLeft(2, '0');
            string day = _persianCalendar.GetDayOfMonth(dateTime).ToString(CultureInfo.InvariantCulture).PadLeft(2, '0');
            string hour = dateTime.Hour.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0');
            string minute = dateTime.Minute.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0');
            string second = dateTime.Second.ToString(CultureInfo.InvariantCulture).PadLeft(2, '0');

            // Format the Persian date and time
            return $"{year}/{month}/{day} {hour}:{minute}:{second}";
        }
        public static (string, string) GetPersianMonthDates(int startMonth, int startYear)
        {

            var firstDayOfMonth = _persianCalendar.ToDateTime(startYear, startMonth, 1, 0, 0, 0, 0);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

            var firstDayPersianDate = _persianCalendar.GetYear(firstDayOfMonth).ToString(CultureInfo.InvariantCulture).PadLeft(2, '0')
                + "/" + _persianCalendar.GetMonth(firstDayOfMonth).ToString(CultureInfo.InvariantCulture).PadLeft(2, '0')
                + "/" + _persianCalendar.GetDayOfMonth(firstDayOfMonth).ToString(CultureInfo.InvariantCulture).PadLeft(2, '0');

            var lastDayPersianDate = _persianCalendar.GetYear(lastDayOfMonth).ToString(CultureInfo.InvariantCulture).PadLeft(2, '0')
                + "/" + _persianCalendar.GetMonth(lastDayOfMonth).ToString(CultureInfo.InvariantCulture).PadLeft(2, '0') + "/"
                + _persianCalendar.GetDayOfMonth(lastDayOfMonth).ToString(CultureInfo.InvariantCulture).PadLeft(2, '0');

            return (firstDayPersianDate, lastDayPersianDate);
        }
        public static bool PersianDatesAreInSameYearAndMonth(this string persianDate, int targetPersianYear, int targetPersianMonth)
        {
            persianDate.GetPersianDateMonthYearNumbers(out int sourcePersianYear, out int sourcePersianMonth);
            if (sourcePersianYear.Equals(targetPersianYear) && sourcePersianMonth.Equals(targetPersianMonth))
                return true;
            return false;
        }
        public static void GetPersianDateMonthYearNumbers(this string persianDate, out int persianYear, out int persianMonth)
        {
            if (string.IsNullOrWhiteSpace(persianDate))
                throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, CommonMessages.InputPersianDateIsNotValid, persianDate));

            string[] parts = persianDate.Split('/');

            if (parts.Length != 3)
                throw new FormatException(string.Format(CultureInfo.InvariantCulture, CommonMessages.InputPersianDateIsNotValid, persianDate));

            if (!int.TryParse(parts[0], out persianYear))
                throw new FormatException(string.Format(CultureInfo.InvariantCulture, CommonMessages.InputPersianDateIsNotValid, persianDate));

            if (!int.TryParse(parts[1], out persianMonth))
                throw new FormatException(string.Format(CultureInfo.InvariantCulture, CommonMessages.InputPersianDateIsNotValid, persianDate));

        }
        public static bool DateIsValidForReservation(this string persianDate)
        {
            persianDate.GetPersianDateMonthYearNumbers(out int sourcePersianYear, out int sourcePersianMonth);

            var date = DateTime.Now;

            var persianYear = _persianCalendar.GetYear(date);
            var persianMonth = _persianCalendar.GetMonth(date);

            if (sourcePersianYear > persianYear || (sourcePersianYear == persianYear && sourcePersianMonth > persianMonth))
                throw new ArgumentException(CommonMessages.InputPersianDateMustBeLesserThanCurrentDate);

            return true;
        }
        public static bool IsPersianDate(this string persianDate)
        {
            var (year, month, day) = ParsePersianDateParts(persianDate);

            ValidatePersianYear(year, persianDate);
            ValidatePersianMonth(month, persianDate);
            ValidatePersianDay(year, month, day, persianDate);

            return true;
        }

        private static (int Year, int Month, int Day) ParsePersianDateParts(string persianDate)
        {
            if (string.IsNullOrWhiteSpace(persianDate))
                throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, CommonMessages.InputPersianDateIsNotValid, persianDate));

            string[] parts = persianDate.Split('/');
            if (parts.Length != 3)
                throw new FormatException(string.Format(CultureInfo.InvariantCulture, CommonMessages.InputPersianDateIsNotValid, persianDate));

            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = ConvertPersianDigitsToEnglish(parts[i]);
            }

            if (!int.TryParse(parts[0], out int year) ||
                !int.TryParse(parts[1], out int month) ||
                !int.TryParse(parts[2], out int day))
                throw new FormatException(string.Format(CultureInfo.InvariantCulture, CommonMessages.InputPersianDateIsNotValid, persianDate));

            return (year, month, day);
        }

        private static void ValidatePersianYear(int year, string persianDate)
        {
            if (year < 1300 || year > 1500)
                throw new FormatException(string.Format(CultureInfo.InvariantCulture, CommonMessages.InputPersianDateIsNotValid, persianDate));
        }

        private static void ValidatePersianMonth(int month, string persianDate)
        {
            if (month < 1 || month > 12)
                throw new FormatException(string.Format(CultureInfo.InvariantCulture, CommonMessages.InputPersianDateIsNotValid, persianDate));
        }

        private static void ValidatePersianDay(int year, int month, int day, string persianDate)
        {
            if (month <= 6 && (day < 1 || day > 31))
                throw new FormatException(string.Format(CultureInfo.InvariantCulture, CommonMessages.InputPersianDateIsNotValid, persianDate));

            if (month > 6 && month < 12 && (day < 1 || day > 30))
                throw new FormatException(string.Format(CultureInfo.InvariantCulture, CommonMessages.InputPersianDateIsNotValid, persianDate));

            if (month == 12)
            {
                bool isLeapYear = IsLeapPersianYear(year);
                int maxDay = isLeapYear ? 30 : 29;

                if (day < 1 || day > maxDay)
                    throw new FormatException(string.Format(CultureInfo.InvariantCulture, CommonMessages.InputPersianDateIsNotValid, persianDate));
            }
        }

        public static string ConvertPersianDigitsToEnglish(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            var sb = new System.Text.StringBuilder();

            foreach (char c in input)
            {
                if (c >= '\u06F0' && c <= '\u06F9')
                {
                    sb.Append((char)(c - '\u06F0' + '0'));
                }
                else if (c >= '\u0660' && c <= '\u0669')
                {
                    sb.Append((char)(c - '\u0660' + '0'));
                }
                else
                {
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }

        private static bool IsLeapPersianYear(int persianYear)
        {
            int[] leapYears = { 1, 5, 9, 13, 17, 22, 26, 30 };
            int remainder = persianYear % 33;

            return Array.IndexOf(leapYears, remainder) != -1;
        }
    }
}
