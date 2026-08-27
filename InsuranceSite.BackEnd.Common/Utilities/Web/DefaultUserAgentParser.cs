using UAParser;

namespace InsuranceSite.BackEnd.Common.Utilities.Web
{
    public class DefaultUserAgentParser : IUserAgentParser
    {
        public string GetBrowserName(string userAgent)
        {
            var parser = Parser.GetDefault();
            var result = parser.Parse(userAgent);
            return !string.IsNullOrEmpty(result.UA.Family) ? result.UA.Family : "Unknown";
        }

        public string GetBrowserVersion(string userAgent)
        {
            var parser = Parser.GetDefault();
            var result = parser.Parse(userAgent);
            return !string.IsNullOrEmpty(result.UA.Family)
                ? $"{result.UA.Major}.{result.UA.Minor}.{result.UA.Patch}"
                : "Unknown";
        }

        public string GetOperatingSystem(string userAgent)
        {
            var parser = Parser.GetDefault();
            var result = parser.Parse(userAgent);
            return !string.IsNullOrEmpty(result.OS.Family)
                ? $"{result.OS.Family} : {result.OS.Major}.{result.OS.Minor}.{result.OS.Patch}"
                : "Unknown";
        }
    }
}