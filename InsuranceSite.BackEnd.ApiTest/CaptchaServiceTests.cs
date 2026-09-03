using System.Collections.Concurrent;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using InsuranceSite.BackEnd.Services.Captcha;

namespace InsuranceSite.BackEnd.ApiTest
{
    public sealed class CaptchaSvgGeneratorTests
    {
        private readonly CaptchaSvgGenerator _generator = new();

        [Fact]
        public void Generate_ReturnsSvgDataUrl()
        {
            var (text, dataUrl) = _generator.Generate();

            Assert.StartsWith("data:image/svg+xml;base64,", dataUrl);

            var base64 = dataUrl["data:image/svg+xml;base64,".Length..];
            var svg = Encoding.UTF8.GetString(Convert.FromBase64String(base64));
            Assert.Contains("<svg", svg);
            Assert.EndsWith("</svg>", svg);
        }

        [Fact]
        public void Generate_ReturnsFiveCharTextWithLetterAndDigit()
        {
            for (var i = 0; i < 20; i++)
            {
                var (text, _) = _generator.Generate();

                Assert.Equal(5, text.Length);
                Assert.Contains(text, c => char.IsLetter(c));
                Assert.Contains(text, c => char.IsDigit(c));
            }
        }

        [Fact]
        public void Generate_UsesOnlyAllowedCharacters()
        {
            const string allowed = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789";

            for (var i = 0; i < 20; i++)
            {
                var (text, _) = _generator.Generate();

#pragma warning disable S3415 // Assertion arguments are in correct order: expected substring, actual string.
                Assert.All(text, c => Assert.Contains(c.ToString(), allowed));
#pragma warning restore S3415 // Assertion arguments are in correct order: expected substring, actual string.
            }
        }
    }

    public sealed class CaptchaChallengeStoreTests
    {
        private readonly CaptchaChallengeStore _store = new();

        private static string Sha256Hex(string value) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

        private static int FindNonce(string challenge, int difficulty)
        {
            var target = new string('0', difficulty);
            for (var nonce = 0; ; nonce++)
            {
                if (Sha256Hex(challenge + nonce).StartsWith(target, StringComparison.OrdinalIgnoreCase))
                    return nonce;
            }
        }

        private static int FindInvalidNonce(string challenge, int difficulty)
        {
            var target = new string('0', difficulty);
            for (var nonce = 0; ; nonce++)
            {
                if (!Sha256Hex(challenge + nonce).StartsWith(target, StringComparison.OrdinalIgnoreCase))
                    return nonce;
            }
        }

        [Fact]
        public void Validate_ReturnsTrue_WhenEverythingMatches()
        {
            _store.Create("id-1", "challenge-abc", "AbC12");

            var valid = _store.Validate("id-1", "challenge-abc", "AbC12", nonce: 0, difficulty: 0);

            Assert.True(valid);
        }

        [Fact]
        public void Validate_IsCaseInsensitiveOnCaptchaText()
        {
            _store.Create("id-2", "challenge-xyz", "AbC12");

            var valid = _store.Validate("id-2", "challenge-xyz", "abc12", nonce: 0, difficulty: 0);

            Assert.True(valid);
        }

        [Fact]
        public void Validate_ReturnsFalse_WhenIdUnknown()
        {
            _store.Create("id-3", "challenge-1", "AbC12");

            var valid = _store.Validate("id-unknown", "challenge-1", "AbC12", nonce: 0, difficulty: 0);

            Assert.False(valid);
        }

        [Fact]
        public void Validate_ReturnsFalse_WhenChallengeMismatch()
        {
            _store.Create("id-4", "challenge-1", "AbC12");

            var valid = _store.Validate("id-4", "challenge-2", "AbC12", nonce: 0, difficulty: 0);

            Assert.False(valid);
        }

        [Fact]
        public void Validate_ReturnsFalse_WhenCaptchaTextMismatch()
        {
            _store.Create("id-5", "challenge-1", "AbC12");

            var valid = _store.Validate("id-5", "challenge-1", "Wrong", nonce: 0, difficulty: 0);

            Assert.False(valid);
        }

        [Fact]
        public void Validate_ReturnsTrue_WhenPowSatisfied()
        {
            const string challenge = "pow-challenge";
            _store.Create("id-6", challenge, "AbC12");

            var nonce = FindNonce(challenge, difficulty: 1);
            var valid = _store.Validate("id-6", challenge, "AbC12", nonce, difficulty: 1);

            Assert.True(valid);
        }

        [Fact]
        public void Validate_ReturnsFalse_WhenPowNotSatisfied()
        {
            const string challenge = "pow-challenge-2";
            _store.Create("id-7", challenge, "AbC12");

            var nonce = FindInvalidNonce(challenge, difficulty: 1);
            var valid = _store.Validate("id-7", challenge, "AbC12", nonce, difficulty: 1);

            Assert.False(valid);
        }

        [Fact]
        public void Validate_ReturnsFalse_WhenChallengeExpired()
        {
            _store.Create("id-8", "challenge-1", "AbC12");

            var entriesField = typeof(CaptchaChallengeStore).GetField(
                "_entries", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(entriesField);

            var entries = (ConcurrentDictionary<string, CaptchaChallengeEntry>)entriesField!.GetValue(_store)!;
            Assert.True(entries.TryGetValue("id-8", out var entry));

            var createdAtProperty = typeof(CaptchaChallengeEntry).GetProperty(nameof(CaptchaChallengeEntry.CreatedAt))!;
            createdAtProperty.SetValue(entry, DateTimeOffset.UtcNow.AddMinutes(-6));

            var valid = _store.Validate("id-8", "challenge-1", "AbC12", nonce: 0, difficulty: 0);

            Assert.False(valid);
        }
    }
}



