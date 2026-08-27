using System.Text.RegularExpressions;

namespace InsuranceSite.BackEnd.Common.Validators
{
    public static class PhoneNumberValidator
    {
        // Timeout-bounded regexes to defend against catastrophic backtracking (ReDoS).
        private static readonly TimeSpan s_regexTimeout = TimeSpan.FromMilliseconds(100);
        private static readonly Regex s_stripChars = new(@"[\s\-()]", RegexOptions.Compiled, s_regexTimeout);
        private static readonly Regex s_mobile = new(@"^09\d{9}$", RegexOptions.Compiled, s_regexTimeout);
        private static readonly Regex s_intlPlus = new(@"^\+989\d{9}$", RegexOptions.Compiled, s_regexTimeout);
        private static readonly Regex s_intl00 = new(@"^00989\d{9}$", RegexOptions.Compiled, s_regexTimeout);
        public static bool IsValidIranianPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            // Remove spaces, dashes, and parentheses
            var normalizedNumber = s_stripChars.Replace(phoneNumber, "");

            // Check for Iranian format (09XXXXXXXXX)
            if (s_mobile.IsMatch(normalizedNumber))
                return true;

            // Check for international format (+989XXXXXXXXX)
            if (s_intlPlus.IsMatch(normalizedNumber))
                return true;

            // Check for international format with 00 instead of + (00989XXXXXXXXX)
            if (s_intl00.IsMatch(normalizedNumber))
                return true;

            return false;
        }
    }
}
