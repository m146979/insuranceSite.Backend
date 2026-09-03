using System.Net;
using System.Net.Http.Json;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;

using Xunit;

using InsuranceSite.BackEnd.ApiTest.Infrastructure;

namespace InsuranceSite.BackEnd.ApiTest
{
    /// <summary>
    /// End-to-end tests of the authentication flow in MockMode: login issues an HttpOnly
    /// JWT cookie, permission checks read it, and logout clears every auth cookie.
    /// </summary>
    public class MockAuthenticationFlowTests : IClassFixture<AppFactory>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public MockAuthenticationFlowTests(AppFactory factory)
        {
            _factory = factory;
        }

        private static readonly int[] PermissionIds = [1, 2, 3];

        private static FormUrlEncodedContent LoginForm(string username = "mock.user") =>
            new(new Dictionary<string, string>
            {
                ["Username"] = username,
                ["Password"] = "mock-password"
            });

        /// <summary>
        /// Creates a raw TestServer client (no cookie-container handler, which does not resend
        /// SameSite cookies) and logs in, attaching the issued JWT cookie explicitly.
        /// </summary>
        private async Task<HttpClient> LoginAndGetAuthenticatedClientAsync()
        {
            var client = new HttpClient(((TestServer)_factory.Server).CreateHandler())
            {
                BaseAddress = new Uri("http://localhost/")
            };

            var login = await client.PostAsync("/api/v1/authentication/login", LoginForm());
            login.EnsureSuccessStatusCode();

            var jwt = login.Headers.GetValues("Set-Cookie")
                .Select(c => c.Split(';', 2)[0])
                .First(c => c.StartsWith("JwtToken=", StringComparison.Ordinal));

            client.DefaultRequestHeaders.Add("Cookie", jwt);
            return client;
        }

        [Fact]
        public async Task Login_IssuesJwtCookieAndReturnsUser()
        {
            var client = _factory.CreateClient();

            var response = await client.PostAsync("/api/v1/authentication/login", LoginForm());

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
            Assert.NotNull(body);
            Assert.Equal("mock.user", body!.UserName);
            Assert.False(string.IsNullOrEmpty(body.AuthenticationToken));

            var setCookie = response.Headers.GetValues("Set-Cookie").ToList();
            Assert.Contains(setCookie, c => c.StartsWith("JwtToken=", StringComparison.Ordinal) && c.Contains("httponly", StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public async Task Login_WithoutUsername_ReturnsBadRequest()
        {
            var client = _factory.CreateClient();

            var response = await client.PostAsync("/api/v1/authentication/login",
                new FormUrlEncodedContent(new Dictionary<string, string> { ["Password"] = "x" }));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task AntiforgeryToken_IssuesTokenAndCookie()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/api/v1/authentication/antiforgery-token");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var body = await response.Content.ReadFromJsonAsync<AntiforgeryResponse>();
            Assert.NotNull(body);
            Assert.False(string.IsNullOrEmpty(body!.Token));
            Assert.False(string.IsNullOrEmpty(body.HeaderName));
            Assert.Contains(response.Headers.GetValues("Set-Cookie"), c => c.StartsWith("XSRF-TOKEN=", StringComparison.Ordinal));
        }

        [Fact]
        public async Task RefreshCsrf_ReturnsNewToken()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/api/v1/authentication/refresh-csrf");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var body = await response.Content.ReadFromJsonAsync<RefreshCsrfResponse>();
            Assert.NotNull(body);
            Assert.False(string.IsNullOrEmpty(body!.Token));
            Assert.True(body.Timestamp > 0);
        }

        [Fact]
        public async Task CheckTokenValidity_WithoutCookie_ReturnsNoContent()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/api/v1/authentication/token");

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Fact]
        public async Task CheckTokenValidity_WithMockJwtCookie_ReturnsUserDto()
        {
            var client = await LoginAndGetAuthenticatedClientAsync();

            var response = await client.GetAsync("/api/v1/authentication/token");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task CheckPermission_WithMockJwtCookie_ReturnsTrue()
        {
            var client = await LoginAndGetAuthenticatedClientAsync();

            var response = await client.GetAsync("/api/v1/authentication/check-permission?permissionId=1");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var granted = await response.Content.ReadFromJsonAsync<bool>();
            Assert.True(granted);
        }

        [Fact]
        public async Task CheckPermissions_Bulk_WithMockJwtCookie_ReturnsAllTrue()
        {
            var client = await LoginAndGetAuthenticatedClientAsync();

            var response = await client.PostAsJsonAsync("/api/v1/authentication/check-permissions", PermissionIds);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = await response.Content.ReadFromJsonAsync<Dictionary<int, bool>>();
            Assert.NotNull(result);
            Assert.True(result!.Values.All(v => v));
        }

        [Fact]
        public async Task CheckPermission_MockMode_GrantsWithoutAuth()
        {
            // MockMode short-circuits permission checks: every permission is granted
            // without any cookie (real-mode 401s are covered by the empty-cookie path
            // in non-mock environments).
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/api/v1/authentication/check-permission?permissionId=1");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var granted = await response.Content.ReadFromJsonAsync<bool>();
            Assert.True(granted);
        }

        [Fact]
        public async Task Logout_ClearsAuthCookies()
        {
            var client = await LoginAndGetAuthenticatedClientAsync();

            var response = await client.PostAsync("/api/v1/authentication/logout", content: null);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var setCookie = response.Headers.GetValues("Set-Cookie").ToList();
            // Expired cookies are echoed back for every auth cookie name.
            Assert.Contains(setCookie, c => c.StartsWith("JwtToken=", StringComparison.Ordinal));
            Assert.Contains(setCookie, c => c.StartsWith("XSRF-TOKEN=", StringComparison.Ordinal));
        }

        [Fact]
        public async Task SendOtp_WithValidCaptcha_IsAccepted()
        {
            var client = _factory.CreateClient();

            // Obtain a real captcha challenge, solve it via the store-backed verify endpoint mock:
            // MockMode + Difficulty=1 challenges are designed to be solved by the test harness.
            var challengeResp = await client.GetAsync("/api/auth/challenge");
            challengeResp.EnsureSuccessStatusCode();
            var challenge = await challengeResp.Content.ReadFromJsonAsync<ChallengeDto>();
            Assert.NotNull(challenge);

            var response = await client.PostAsJsonAsync("/api/auth/sendOtp", new
            {
                verifyCaptcha = new { id = challenge!.Id, challenge = challenge.Challenge, nonce = 0 },
                formData = new { mobile = "09120000000", captchaText = "", nationalCode = "user.a" }
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task VerifyOtp_WithWrongCode_Fails()
        {
            var client = _factory.CreateClient();

            var response = await client.PostAsJsonAsync("/api/auth/verifyOtp", new
            {
                userName = "user.a",
                otp = "00000"
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var body = await response.Content.ReadFromJsonAsync<VerifyOtpResponse>();
            Assert.NotNull(body);
            Assert.False(body!.VerifiedOTP);
        }

        [Fact]
        public async Task VerifyOtp_WithCode12345_Succeeds()
        {
            var client = _factory.CreateClient();

            var response = await client.PostAsJsonAsync("/api/auth/verifyOtp", new
            {
                userName = "user.a",
                otp = "12345"
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var body = await response.Content.ReadFromJsonAsync<VerifyOtpResponse>();
            Assert.NotNull(body);
            Assert.True(body!.VerifiedOTP);
        }

        private sealed class LoginResponse
        {
            public string AuthenticationToken { get; set; } = string.Empty;
            public byte? NeedPasswordChange { get; set; }
            public string FarsiName { get; set; } = string.Empty;
            public int UserId { get; set; }
            public string UserName { get; set; } = string.Empty;
        }

        private sealed class AntiforgeryResponse
        {
            public string Token { get; set; } = string.Empty;
            public string HeaderName { get; set; } = string.Empty;
        }

        private sealed class RefreshCsrfResponse
        {
            public string Token { get; set; } = string.Empty;
            public string HeaderName { get; set; } = string.Empty;
            public long Timestamp { get; set; }
        }

        private sealed class ChallengeDto
        {
            public string Challenge { get; set; } = string.Empty;
            public int Difficulty { get; set; }
            public string Id { get; set; } = string.Empty;
            public string DataUrl { get; set; } = string.Empty;
        }

        private sealed class VerifyOtpResponse
        {
            public bool VerifiedOTP { get; set; }
            public string Message { get; set; } = string.Empty;
        }
    }
}
