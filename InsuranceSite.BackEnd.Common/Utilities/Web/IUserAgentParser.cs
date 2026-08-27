namespace InsuranceSite.BackEnd.Common.Utilities.Web
{
    public interface IUserAgentParser
    {
        string GetBrowserName(string userAgent);
        string GetBrowserVersion(string userAgent);
        string GetOperatingSystem(string userAgent);
    }
}