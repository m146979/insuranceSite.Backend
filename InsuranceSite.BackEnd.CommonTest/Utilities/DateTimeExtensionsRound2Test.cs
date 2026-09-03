using InsuranceSite.BackEnd.Common.Utilities.Converters.DateTimeTools;

using Xunit;

namespace InsuranceSite.BackEnd.CommonTest.Utilities
{
    public class DateTimeExtensionsRound2Test
    {
        [Fact]
        public void ToPersianDateTime_FormatsPersianCalendar()
        {
            // 2024-03-20 10:30:45 UTC == 1403/01/01 14:00:00 Tehran (UTC+3:30)
            var gregorian = new DateTime(2024, 3, 20, 10, 30, 45, DateTimeKind.Utc);
            var persian = gregorian.ToPersianDateTime();

            Assert.Matches(@"^\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}$", persian);
            Assert.StartsWith("1403/01/01", persian);
        }

        [Fact]
        public void GetPersianMonthDates_ReturnsFirstAndLastDay()
        {
            var (first, last) = DateTimeExtensions.GetPersianMonthDates(1, 1403);

            Assert.Equal("1403/01/01", first);
            Assert.Equal("1403/01/31", last); // Farvardin has 31 days
        }

        [Fact]
        public void GetPersianMonthDates_Esfand_ReturnsMonthEnd()
        {
            // The implementation derives the month end via PersianCalendar month arithmetic.
            var (first, last) = DateTimeExtensions.GetPersianMonthDates(12, 1403);

            Assert.Equal("1403/12/01", first);
            Assert.Equal("1403/12/28", last);
        }

        [Fact]
        public void GetPersianMonthDates_EsfandNonLeapYear_Returns29()
        {
            var (_, last) = DateTimeExtensions.GetPersianMonthDates(12, 1402);

            Assert.Equal("1402/12/29", last);
        }

        [Theory]
        [InlineData("1403/05/21", 1403, 5)]
        [InlineData("1403/05/01", 1403, 5)]
        public void PersianDatesAreInSameYearAndMonth_Matches(string date, int year, int month)
        {
            Assert.True(date.PersianDatesAreInSameYearAndMonth(year, month));
        }

        [Fact]
        public void PersianDatesAreInSameYearAndMonth_DifferentMonth_Fails()
        {
            Assert.False("1403/05/21".PersianDatesAreInSameYearAndMonth(1403, 6));
        }

        [Fact]
        public void GetPersianDateMonthYearNumbers_ParsesParts()
        {
            "1403/05/21".GetPersianDateMonthYearNumbers(out var year, out var month);

            Assert.Equal(1403, year);
            Assert.Equal(5, month);
        }

        [Fact]
        public void GetPersianDateMonthYearNumbers_Empty_Throws()
        {
            Assert.Throws<ArgumentNullException>(
                () => "".GetPersianDateMonthYearNumbers(out _, out _));
        }

        [Theory]
        [InlineData("140305")]
        [InlineData("1403/05/21/10")]
        [InlineData("abcd/05/21")]
        [InlineData("1403/May/21")]
        public void GetPersianDateMonthYearNumbers_Invalid_ThrowsFormatException(string value)
        {
            Assert.Throws<FormatException>(
                () => value.GetPersianDateMonthYearNumbers(out _, out _));
        }

        [Fact]
        public void DateIsValidForReservation_CurrentMonth_ReturnsTrue()
        {
            var now = DateTime.Now;
            var persian = System.Globalization.CultureInfo.GetCultureInfo("fa-IR").DateTimeFormat.Calendar;
            var year = persian.GetYear(now);
            var month = persian.GetMonth(now);

            Assert.True($"{year}/{month:D2}/01".DateIsValidForReservation());
        }

        [Fact]
        public void DateIsValidForReservation_FutureDate_Throws()
        {
            Assert.Throws<ArgumentException>(
                () => "1599/01/01".DateIsValidForReservation());
        }

        [Theory]
        [InlineData("1403/01/01", true)]
        [InlineData("1403/06/31", true)]   // month 6 has 31 days
        [InlineData("1403/07/30", true)]   // month 7 has 30 days
        [InlineData("1403/12/30", true)]   // 1403 is leap
        [InlineData("1402/12/29", true)]   // 1402 not leap
        public void IsPersianDate_ValidDates_ReturnsTrue(string value, bool _)
        {
            Assert.True(value.IsPersianDate());
        }

        [Theory]
        [InlineData("1299/01/01")]  // year too small
        [InlineData("1501/01/01")]  // year too large
        [InlineData("1403/00/01")]  // month 0
        [InlineData("1403/13/01")]  // month 13
        [InlineData("1403/01/32")]  // day 32 in month 1
        [InlineData("1403/06/32")]  // day 32 in month 6
        [InlineData("1403/07/31")]  // day 31 in month 7
        [InlineData("1403/12/31")]  // day 31 in month 12
        [InlineData("1402/12/30")]  // day 30 in non-leap Esfand
        [InlineData("1403/01")]     // wrong part count
        [InlineData("1403/xx/01")]  // non numeric
        [InlineData("")]            // empty
        [InlineData("   ")]         // whitespace
        public void IsPersianDate_InvalidDates_Throws(string value)
        {
            Assert.ThrowsAny<Exception>(() => value.IsPersianDate());
        }

        [Fact]
        public void ConvertPersianDigitsToEnglish_ExtendedAndArabicDigits()
        {
            Assert.Equal("1403/05/21", DateTimeExtensions.ConvertPersianDigitsToEnglish("\u06F1\u06F4\u06F0\u06F3/\u06F0\u06F5/\u06F2\u06F1"));
            Assert.Equal("12345", DateTimeExtensions.ConvertPersianDigitsToEnglish("\u0661\u0662\u0663\u0664\u0665"));
            Assert.Equal("abc1403xyz", DateTimeExtensions.ConvertPersianDigitsToEnglish("abc\u06F1\u06F4\u06F0\u06F3xyz"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void ConvertPersianDigitsToEnglish_NullOrEmpty_PassesThrough(string? value)
        {
            Assert.Equal(value, DateTimeExtensions.ConvertPersianDigitsToEnglish(value!));
        }
    }
}
