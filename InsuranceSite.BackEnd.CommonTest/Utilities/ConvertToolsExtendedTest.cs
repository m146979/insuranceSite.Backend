using Xunit;

using InsuranceSite.BackEnd.Common.Utilities.Converters;

namespace InsuranceSite.BackEnd.CommonTest.Utilities
{
    public class ConvertToolsExtendedTest
    {
        [Fact]
        public void DataValAsText_Null_ReturnsNullKeyword()
        {
            Assert.Equal("null", ConvertTools.DataValAsText(null));
        }

        [Theory]
        [InlineData("hello", "'hello'")]
        [InlineData("it's", "'it''s'")]
        public void DataValAsText_String_QuotesAndEscapes(string input, string expected)
        {
            Assert.Equal(expected, ConvertTools.DataValAsText(input));
        }

        [Fact]
        public void DataValAsText_Guid_Quotes()
        {
            var g = Guid.NewGuid();
            Assert.Equal("'" + g + "'", ConvertTools.DataValAsText(g));
        }

        [Fact]
        public void DataValAsText_Float_UsesInvariant()
        {
            Assert.Equal("3.14", ConvertTools.DataValAsText(3.14f));
        }

        [Fact]
        public void DataValAsText_DateTime_FormatsInvariant()
        {
            var dt = new DateTime(2026, 1, 2, 3, 4, 5);
            Assert.Equal("'2026-01-02 03:04:05'", ConvertTools.DataValAsText(dt));
        }

        [Fact]
        public void DataValAsText_Bool_MapsToBit()
        {
            Assert.Equal("1", ConvertTools.DataValAsText(true));
            Assert.Equal("0", ConvertTools.DataValAsText(false));
        }

        [Fact]
        public void DataValAsText_ByteArray_UsesHex()
        {
            var result = ConvertTools.DataValAsText(new byte[] { 0xAB, 0xCD });
            Assert.Equal("0xABCD", result);
        }

        [Fact]
        public void TypeToDBType_KnownTypes_Maps()
        {
            Assert.Equal(System.Data.DbType.Int32, ConvertTools.TypeToDBType(typeof(int)));
            Assert.Equal(System.Data.DbType.String, ConvertTools.TypeToDBType(typeof(string)));
            Assert.Equal(System.Data.DbType.Boolean, ConvertTools.TypeToDBType(typeof(bool)));
            // char is converted to string per implementation note
            Assert.Equal(System.Data.DbType.String, ConvertTools.TypeToDBType(typeof(char)));
        }

        [Fact]
        public void TypeToDBType_Null_Throws()
        {
            Assert.Throws<System.ArgumentNullException>(() => ConvertTools.TypeToDBType(null!));
        }
    }
}
