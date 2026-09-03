using InsuranceSite.BackEnd.Common.Utilities.Converters;

using Xunit;

namespace InsuranceSite.BackEnd.CommonTest.Utilities
{
    public class ConvertToolsRound2Test
    {
        [Theory]
        [InlineData(1.5f, "1.5")]
        [InlineData(0f, "0")]
        [InlineData(-2.25f, "-2.25")]
        public void FloatToStr_UsesInvariantCulture(float value, string expected)
        {
            Assert.Equal(expected, ConvertTools.FloatToStr(value));
        }

        [Fact]
        public void ByteArrayToHexString_FormatsWithPrefix()
        {
            Assert.Equal("0x0AFF10", ConvertTools.ByteArrayToHexString([0x0A, 0xFF, 0x10]));
        }

        [Fact]
        public void ByteArrayToHexString_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => ConvertTools.ByteArrayToHexString(null!));
        }

        [Fact]
        public void DataValAsText_String_EscapesQuotes()
        {
            Assert.Equal("'it''s'", ConvertTools.DataValAsText("it's"));
        }

        [Fact]
        public void DataValAsText_Guid_IsQuoted()
        {
            var guid = Guid.Parse("12345678-1234-1234-1234-123456789abc");
            Assert.Equal("'12345678-1234-1234-1234-123456789abc'", ConvertTools.DataValAsText(guid));
        }

        [Fact]
        public void DataValAsText_Float_IsUnquoted()
        {
            Assert.Equal("3.5", ConvertTools.DataValAsText(3.5f));
        }

        [Fact]
        public void DataValAsText_DateTime_IsQuotedInvariant()
        {
            var dt = new DateTime(2026, 1, 2, 3, 4, 5);
            Assert.Equal("'2026-01-02 03:04:05'", ConvertTools.DataValAsText(dt));
        }

        [Fact]
        public void DataValAsText_TimeSpan_IsQuoted()
        {
            Assert.Equal("'02:03:04'", ConvertTools.DataValAsText(new TimeSpan(2, 3, 4)));
        }

        [Theory]
        [InlineData(true, "1")]
        [InlineData(false, "0")]
        public void DataValAsText_Bool_IsBinary(bool value, string expected)
        {
            Assert.Equal(expected, ConvertTools.DataValAsText(value));
        }

        [Fact]
        public void DataValAsText_ByteArray_IsHexString()
        {
            Assert.Equal("0x0A0B", ConvertTools.DataValAsText((byte[]) [0x0A, 0x0B]));
        }

        [Fact]
        public void DataValAsText_OtherTypes_FallBackToString()
        {
            Assert.Equal("42", ConvertTools.DataValAsText(42));
        }

        [Fact]
        public void DataValAsText_Null_ReturnsNullLiteral()
        {
            Assert.Equal("null", ConvertTools.DataValAsText(null));
        }

        [Fact]
        public void TypeToDBType_Char_MapsToString()
        {
            Assert.Equal(System.Data.DbType.String, ConvertTools.TypeToDBType(typeof(char)));
            Assert.Equal(System.Data.DbType.Int32, ConvertTools.TypeToDBType(typeof(int)));
        }

        [Theory]
        [InlineData(typeof(bool), System.Data.SqlDbType.Bit)]
        [InlineData(typeof(byte), System.Data.SqlDbType.TinyInt)]
        [InlineData(typeof(char), System.Data.SqlDbType.Char)]
        [InlineData(typeof(DateTime), System.Data.SqlDbType.DateTime)]
        [InlineData(typeof(decimal), System.Data.SqlDbType.Decimal)]
        [InlineData(typeof(double), System.Data.SqlDbType.Float)]
        [InlineData(typeof(short), System.Data.SqlDbType.SmallInt)]
        [InlineData(typeof(int), System.Data.SqlDbType.Int)]
        [InlineData(typeof(long), System.Data.SqlDbType.BigInt)]
        [InlineData(typeof(string), System.Data.SqlDbType.VarChar)]
        [InlineData(typeof(sbyte), System.Data.SqlDbType.VarChar)] // default branch
        public void TypeToSqlDBType_MapsTypeCodes(Type type, System.Data.SqlDbType expected)
        {
            Assert.Equal(expected, ConvertTools.TypeToSqlDBType(type));
        }

        [Fact]
        public void TypeToDBType_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => ConvertTools.TypeToDBType(null!));
        }

        [Fact]
        public void FromHexString_ParsesBytes()
        {
            Assert.Equal(new byte[] { 0x0A, 0xFF }, ConvertTools.FromHexString("0AFF"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void FromHexString_NullOrEmpty_Throws(string? value)
        {
            Assert.Throws<ArgumentNullException>(() => ConvertTools.FromHexString(value!));
        }

        [Fact]
        public void FromHexString_OddLength_Throws()
        {
            Assert.Throws<ArgumentException>(() => ConvertTools.FromHexString("0AB"));
        }

        [Fact]
        public void ToHexString_FormatsBytes()
        {
            Assert.Equal("0A0BFF", ConvertTools.ToHexString([0x0A, 0x0B, 0xFF]));
        }
    }
}
