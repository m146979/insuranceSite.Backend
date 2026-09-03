using Xunit;

using InsuranceSite.BackEnd.Common.Utilities.Converters.DateTimeTools;

namespace InsuranceSite.BackEnd.CommonTest.Utilities
{
    public class DateTimeExtensionsTest
    {
        [Fact]
        public void ToPersianDateTime_FormatsYearMonthDayTime()
        {
            // 2026-01-02 03:04:05 maps to Persian 1404/10/12
            var dt = new System.DateTime(2026, 1, 2, 3, 4, 5);
            Assert.Equal("1404/10/12 03:04:05", DateTimeExtensions.ToPersianDateTime(dt));
        }

        [Fact]
        public void GetPersianMonthDates_ReturnsFirstAndLastDay()
        {
            var (first, last) = DateTimeExtensions.GetPersianMonthDates(1, 1404);
            Assert.Equal("1404/01/01", first);
            Assert.Equal("1404/01/31", last);
        }

        [Theory]
        [InlineData("1404/10/12", 1404, 10, true)]
        [InlineData("1404/05/01", 1404, 10, false)]
        [InlineData("1403/10/12", 1404, 10, false)]
        public void PersianDatesAreInSameYearAndMonth_Works(string persianDate, int year, int month, bool expected)
        {
            Assert.Equal(expected, DateTimeExtensions.PersianDatesAreInSameYearAndMonth(persianDate, year, month));
        }

        [Theory]
        [InlineData("1404/10/12")]
        [InlineData("1403/12/30")]
        [InlineData("1404/01/01")]
        public void IsPersianDate_Valid_DoesNotThrow(string persianDate)
        {
            Assert.True(DateTimeExtensions.IsPersianDate(persianDate));
        }

        [Theory]
        [InlineData("1404/13/01")]   // month > 12
        [InlineData("1404/10/32")]   // day > 31
        [InlineData("1299/01/01")]   // year < 1300
        [InlineData("1501/01/01")]   // year > 1500
        [InlineData("not-a-date")]
        [InlineData("")]
        [InlineData(null)]
        public void IsPersianDate_Invalid_Throws(string persianDate)
        {
            Assert.ThrowsAny<System.Exception>(() => DateTimeExtensions.IsPersianDate(persianDate));
        }

        [Theory]
        [InlineData("۱۴۰۴/۱۰/۱۲", "1404/10/12")]
        [InlineData("1404/10/12", "1404/10/12")]
        [InlineData("", "")]
        public void ConvertPersianDigitsToEnglish_RoundTrips(string input, string expected)
        {
            Assert.Equal(expected, DateTimeExtensions.ConvertPersianDigitsToEnglish(input));
        }

        [Fact]
        public void GetPersianDateMonthYearNumbers_Parses()
        {
            DateTimeExtensions.GetPersianDateMonthYearNumbers("1404/10/12", out int year, out int month);
            Assert.Equal(1404, year);
            Assert.Equal(10, month);
        }

        [Theory]
        [InlineData("")]
        [InlineData("1404-10-12")]
        [InlineData("bad")]
        public void GetPersianDateMonthYearNumbers_Invalid_Throws(string persianDate)
        {
            Assert.ThrowsAny<System.Exception>(() =>
                DateTimeExtensions.GetPersianDateMonthYearNumbers(persianDate, out _, out _));
        }

        [Fact]
        public void DateIsValidForReservation_PastOrCurrent_ReturnsTrue()
        {
            // A date far in the past is always <= now
            Assert.True(DateTimeExtensions.DateIsValidForReservation("1390/01/01"));
        }
    }
}
