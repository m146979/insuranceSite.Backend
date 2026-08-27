using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace InsuranceSite.BackEnd.Services.Captcha
{
    public class CaptchaChallengeEntry
    {
        public string Challenge { get; init; } = string.Empty;
        public string CaptchaText { get; init; } = string.Empty;
        public DateTimeOffset CreatedAt { get; init; }
    }

    public class CaptchaChallengeStore
    {
        private readonly ConcurrentDictionary<string, CaptchaChallengeEntry> _entries = new();
        private static readonly TimeSpan Expiry = TimeSpan.FromMinutes(5);

        // Hard cap so the unauthenticated challenge endpoint cannot grow memory without bound.
        private const int MaxEntries = 10_000;

        public void Create(string id, string challenge, string captchaText)
        {
            SweepExpired();

            if (_entries.Count >= MaxEntries)
            {
                // Refuse new challenges once the cap is hit; existing entries keep expiring.
                return;
            }

            _entries[id] = new CaptchaChallengeEntry
            {
                Challenge = challenge,
                CaptchaText = captchaText,
                CreatedAt = DateTimeOffset.UtcNow
            };
        }

        public bool Validate(string id, string challenge, string captchaText, int nonce, int difficulty)
        {
            if (!_entries.TryGetValue(id, out var entry))
                return false;
            if (DateTimeOffset.UtcNow - entry.CreatedAt > Expiry)
            {
                ArgumentNullException.ThrowIfNull(captchaText);
                _entries.TryRemove(id, out _);
                return false;
            }
            if (!string.Equals(entry.Challenge, challenge, StringComparison.Ordinal))
                return false;
            if (!string.Equals(entry.CaptchaText.Trim(), captchaText.Trim(), StringComparison.OrdinalIgnoreCase))
                return false;
            if (!IsPowValid(challenge, nonce, difficulty))
                return false;

            // One-time use: a validated challenge cannot be replayed.
            _entries.TryRemove(id, out _);
            return true;
        }

        private void SweepExpired()
        {
            var now = DateTimeOffset.UtcNow;
            foreach (var entry in _entries)
            {
                if (now - entry.Value.CreatedAt > Expiry)
                    _entries.TryRemove(entry.Key, out _);
            }
        }

        private static bool IsPowValid(string challenge, int nonce, int difficulty)
        {
            var target = new string('0', Math.Max(0, difficulty));
            if (target.Length == 0)
                return true;

            var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(challenge + nonce)));
            return hash.StartsWith(target, StringComparison.OrdinalIgnoreCase);
        }
    }
}

