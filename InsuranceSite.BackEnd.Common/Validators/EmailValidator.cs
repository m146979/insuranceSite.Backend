using System.Text.RegularExpressions;

namespace InsuranceSite.BackEnd.Common.Validators
{
    public static class EmailValidator
    {
        // Cached, timeout-bounded regex to defend against catastrophic backtracking (ReDoS).
        // NOTE: the domain label separator is `\.` (dot), not `]` — a literal `]` would reject all
        // normal addresses (e.g. user@example.com).
        private static readonly Regex s_emailRegex = new(
            @"^(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*|""(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21\x23-\x5b\x5d-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])*"")@(?:(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?|\[(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?|[a-z0-9-]*[a-z0-9]:(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21-\x5a\x53-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])+)\])$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled,
            TimeSpan.FromMilliseconds(250));

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                // RFC 5322 compliant pattern for email validation
                return s_emailRegex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        public static bool IsValidEmailSimple(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Contains @ and at least one dot after @
            int atIndex = email.IndexOf('@', StringComparison.Ordinal);
            return atIndex > 0
                && atIndex < email.Length - 1
                && email.IndexOf('.', atIndex) > atIndex;
        }


        public static bool IsValidEmailWithLengthCheck(string email)
        {
            ArgumentNullException.ThrowIfNull(email);
            return email.Length <= 254 && IsValidEmail(email);
        }
    }
}
