using Xunit;

using InsuranceSite.BackEnd.Common.Utilities.Web;

namespace InsuranceSite.BackEnd.CommonTest.Utilities.Web
{
    public class DefaultUserAgentParserTest
    {
        private static readonly DefaultUserAgentParser Parser = new();

        [Fact]
        public void GetBrowserName_KnownAgent_ReturnsFamily()
        {
            var name = Parser.GetBrowserName("Mozilla/5.0 (Windows NT 10.0) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0 Safari/537.36");
            Assert.Equal("Chrome", name);
        }

        [Fact]
        public void GetBrowserName_Empty_ReturnsOther()
        {
            // UAParser returns "Other" for an empty user-agent string.
            Assert.Equal("Other", Parser.GetBrowserName(""));
        }

        [Fact]
        public void GetBrowserName_Null_Throws()
        {
            Assert.ThrowsAny<System.Exception>(() => Parser.GetBrowserName(null!));
        }

        [Fact]
        public void GetBrowserVersion_KnownAgent_ReturnsMajorMinorPatch()
        {
            var version = Parser.GetBrowserVersion("Mozilla/5.0 (Windows NT 10.0) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.5 Safari/537.36");
            Assert.Equal("120.0.5", version);
        }

        [Fact]
        public void GetOperatingSystem_KnownAgent_ReturnsOs()
        {
            var os = Parser.GetOperatingSystem("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0 Safari/537.36");
            Assert.Contains("Windows", os);
        }
    }
}
