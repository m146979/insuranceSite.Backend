using InsuranceSite.BackEnd.Common.Utilities.Converters.DateTimeTools;

namespace InsuranceSite.BackEnd.CommonTest.Utilities
{
    public class DateTimeExtensionsTest
    {
        [Fact]
        public void GetPersianMonthDates_ValidInput_ReturnsCorrectDates()
        {
            // Arrange
            int startMonth = 6;
            int startYear = 1400;

            // Act
            var (firstDay, lastDay) = DateTimeExtensions.GetPersianMonthDates(startMonth, startYear);

            // Assert
            Assert.Equal("1400/06/01", firstDay);
            Assert.Equal("1400/06/31", lastDay);
        }

        [Fact]
        public void GetPersianMonthDates_InvalidMonth_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            int startMonth = 13;
            int startYear = 1400;

            // Act and Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => DateTimeExtensions.GetPersianMonthDates(startMonth, startYear));
        }

        [Fact]
        public void GetPersianMonthDates_InvalidYear_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            int startMonth = 6;
            int startYear = 0;

            // Act and Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => DateTimeExtensions.GetPersianMonthDates(startMonth, startYear));
        }

        [Fact]
        public void GetPersianMonthDates_February_ReturnsCorrectDates()
        {
            // Arrange
            int startMonth = 12;
            int startYear = 1399;

            // Act
            var (firstDay, lastDay) = DateTimeExtensions.GetPersianMonthDates(startMonth, startYear);

            // Assert
            Assert.Equal("1399/12/01", firstDay);
            Assert.Equal("1399/12/28", lastDay);
        }

        [Fact]
        public void GetPersianMonthDates_January_ReturnsCorrectDates()
        {
            // Arrange
            int startMonth = 1;
            int startYear = 1401;

            // Act
            var (firstDay, lastDay) = DateTimeExtensions.GetPersianMonthDates(startMonth, startYear);

            // Assert
            Assert.Equal("1401/01/01", firstDay);
            Assert.Equal("1401/01/31", lastDay);
        }
    }
}
