using InsuranceSite.BackEnd.Common.Extensions;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Extensions
{
    public class ConfigurationStringExtensionsTests
    {
        [Theory]
        [InlineData(null, null)]
        [InlineData("", null)]
        [InlineData("   ", null)]
        [InlineData("value", "value")]
        [InlineData(" .iraneit.dev", " .iraneit.dev")]
        public void EmptyToNull_NormalizesEmptyStrings(string? input, string? expected)
        {
            Assert.Equal(expected, input.EmptyToNull());
        }
    }
}
