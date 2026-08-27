using Xunit;

using InsuranceSite.BackEnd.Common.Utilities.Converters;

namespace InsuranceSite.BackEnd.CommonTest.Utilities
{
    public class ConvertToolsTest
    {
        [Fact]
        public void ToHexString_ThenFromHexString_RoundTrips()
        {
            var original = new byte[] { 0x00, 0x01, 0xAB, 0xCD, 0xEF, 0xFF, 0x10, 0x2A };

            var hex = ConvertTools.ToHexString(original);
            var back = ConvertTools.FromHexString(hex);

            Assert.Equal(original, back);
        }

        [Fact]
        public void ByteArrayToHexString_PrefixesWith0x()
        {
            var result = ConvertTools.ByteArrayToHexString(new byte[] { 0xAB, 0xCD });

            Assert.StartsWith("0x", result);
            Assert.Equal("0xABCD", result);
        }

        [Fact]
        public void FromHexString_NullOrEmpty_ThrowsArgumentNullException()
        {
            Assert.Throws<System.ArgumentNullException>(() => ConvertTools.FromHexString(null!));
            Assert.Throws<System.ArgumentNullException>(() => ConvertTools.FromHexString(string.Empty));
        }

        [Fact]
        public void FromHexString_OddLength_ThrowsArgumentException()
        {
            Assert.Throws<System.ArgumentException>(() => ConvertTools.FromHexString("ABC"));
        }

        [Fact]
        public void FromHexString_InvalidHex_ThrowsFormatException()
        {
            Assert.ThrowsAny<System.FormatException>(() => ConvertTools.FromHexString("ZZZZ"));
        }

        [Fact]
        public void FloatToStr_ReturnsInvariantString()
        {
            Assert.Equal("12.5", ConvertTools.FloatToStr(12.5f));
        }

        [Theory]
        [InlineData(typeof(int), System.Data.SqlDbType.Int)]
        [InlineData(typeof(string), System.Data.SqlDbType.VarChar)]
        [InlineData(typeof(System.DateTime), System.Data.SqlDbType.DateTime)]
        [InlineData(typeof(bool), System.Data.SqlDbType.Bit)]
        public void TypeToSqlDBType_KnownTypes_Maps(System.Type type, System.Data.SqlDbType expected)
        {
            Assert.Equal(expected, ConvertTools.TypeToSqlDBType(type));
        }
    }
}
