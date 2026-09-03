namespace InsuranceSite.BackEnd.Common.Extensions
{
    public static class ConfigurationStringExtensions
    {
        /// <summary>
        /// Normalizes empty or whitespace-only configuration strings to null so that
        /// CookieOptions.Domain never receives an empty string, which would emit an
        /// invalid "Domain=" attribute in Set-Cookie headers and get the cookie rejected.
        /// </summary>
        public static string? EmptyToNull(this string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
