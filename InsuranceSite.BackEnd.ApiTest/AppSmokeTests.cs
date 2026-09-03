using System.Net;
using System.Net.Http.Json;

using Microsoft.AspNetCore.Mvc.Testing;

using Xunit;

using InsuranceSite.BackEnd.ApiTest.Infrastructure;

namespace InsuranceSite.BackEnd.ApiTest
{
    public class AppSmokeTests : IClassFixture<AppFactory>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public AppSmokeTests(AppFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Get_Health_Live_ReturnsOk()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/health/live");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Get_Health_ReturnsOk()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/health");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Get_Status_ReturnsOk()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/status");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Get_SwaggerUi_AvailableInDevelopment()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/swagger/index.html");
            Assert.True(response.StatusCode is HttpStatusCode.OK or HttpStatusCode.Redirect);
        }

        [Fact]
        public async Task Get_CaptchaChallenge_ReturnsChallenge()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/api/auth/challenge");
            response.EnsureSuccessStatusCode();

            var dto = await response.Content.ReadFromJsonAsync<AuthChallengeResponse>();
            Assert.NotNull(dto);
            Assert.False(string.IsNullOrEmpty(dto!.Challenge));
            Assert.False(string.IsNullOrEmpty(dto.Id));
            Assert.False(string.IsNullOrEmpty(dto.DataUrl));
        }

        [Fact]
        public async Task Post_VerifyCaptcha_WithWrongText_ReturnsFalse()
        {
            var client = _factory.CreateClient();

            // Obtain a real challenge so the store has an entry to validate against.
            var challengeResp = await client.GetAsync("/api/auth/challenge");
            challengeResp.EnsureSuccessStatusCode();
            var challenge = await challengeResp.Content.ReadFromJsonAsync<AuthChallengeResponse>();
            Assert.NotNull(challenge);

            var verify = new VerifyCaptchaRequest
            {
                Id = challenge!.Id,
                Challenge = challenge.Challenge,
                CaptchaText = "WRONG-VALUE",
                Nonce = 0,
                Difficulty = 1,
            };

            var response = await client.PostAsJsonAsync("/api/auth/verify-captcha", verify);
            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadFromJsonAsync<VerifyCaptchaResponse>();
            Assert.NotNull(body);
            Assert.False(body!.Validate);
        }

        private sealed class AuthChallengeResponse
        {
            public string Challenge { get; set; } = string.Empty;
            public int Difficulty { get; set; }
            public string Id { get; set; } = string.Empty;
            public string DataUrl { get; set; } = string.Empty;
        }

        private sealed class VerifyCaptchaRequest
        {
            public string Id { get; set; } = string.Empty;
            public string Challenge { get; set; } = string.Empty;
            public string CaptchaText { get; set; } = string.Empty;
            public int Nonce { get; set; }
            public int? Difficulty { get; set; }
        }

        private sealed class VerifyCaptchaResponse
        {
            public bool Validate { get; set; }
        }
    }
}
