using InsuranceSite.BackEnd.Common.Utilities.Web;

using Xunit;

namespace InsuranceSite.BackEnd.CommonTest.Utilities.Web
{
    public class DefaultUserAgentParserRound2Test
    {
        private readonly DefaultUserAgentParser _sut = new();

        [Theory]
        [InlineData(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36",
            "Chrome")]
        [InlineData(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:121.0) Gecko/20100101 Firefox/121.0",
            "Firefox")]
        [InlineData(
            "Mozilla/5.0 (iPhone; CPU iPhone OS 17_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.1 Mobile/15E148 Safari/604.1",
            "Mobile Safari")]
        public void GetBrowserName_ParsesKnownBrowsers(string userAgent, string expected)
        {
            Assert.Equal(expected, _sut.GetBrowserName(userAgent));
        }

        [Fact]
        public void GetBrowserName_EmptyAgent_ReturnsOther()
        {
            var name = _sut.GetBrowserName("");

            Assert.False(string.IsNullOrWhiteSpace(name));
        }

        [Fact]
        public void GetBrowserVersion_Chrome_ReturnsVersionComponents()
        {
            var version = _sut.GetBrowserVersion(
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.6099.109 Safari/537.36");

            Assert.StartsWith("120.", version);
        }

        [Fact]
        public void GetOperatingSystem_Windows_ReturnsWindowsFamily()
        {
            var os = _sut.GetOperatingSystem(
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");

            Assert.StartsWith("Windows", os);
        }

        [Fact]
        public void GetOperatingSystem_Android_ReturnsAndroidFamily()
        {
            var os = _sut.GetOperatingSystem(
                "Mozilla/5.0 (Linux; Android 13; Pixel 7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Mobile Safari/537.36");

            Assert.StartsWith("Android", os);
        }

        [Fact]
        public void GetBrowserVersion_EmptyAgent_ReturnsNonEmpty()
        {
            Assert.False(string.IsNullOrWhiteSpace(_sut.GetBrowserVersion("")));
        }

        [Fact]
        public void GetOperatingSystem_EmptyAgent_ReturnsNonEmpty()
        {
            Assert.False(string.IsNullOrWhiteSpace(_sut.GetOperatingSystem("")));
        }
    }
}
