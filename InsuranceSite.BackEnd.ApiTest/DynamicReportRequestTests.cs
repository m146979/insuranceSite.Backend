using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.DynamicReport;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Responses.DynamicReport;
using InsuranceSite.BackEnd.Application.Validators.ReportValidators;
using System.Text.Json;

namespace InsuranceSite.BackEnd.ApiTest
{
    public sealed class DynamicReportRequestTests
    {
        private readonly GetRawDynamicReportRequestValidator _validator = new();

        [Theory]
        [InlineData("https://example.com/report")]
        [InlineData("/absolute/report")]
        [InlineData("../private/report")]
        public async Task Validator_RejectsUnsafeUrls(string apiUrl)
        {
            var result = await _validator.ValidateAsync(new GetRawDynamicReportRequest
            {
                ApiUrl = apiUrl,
                HttpMethod = "GET"
            });

            Assert.False(result.IsValid);
        }

        [Fact]
        public async Task Validator_RejectsUnsupportedHttpMethods()
        {
            var result = await _validator.ValidateAsync(new GetRawDynamicReportRequest
            {
                ApiUrl = "reports/policy",
                HttpMethod = "CONNECT"
            });

            Assert.False(result.IsValid);
        }

        [Theory]
        [InlineData("""{"data":{"items":[{"id":1}]},"total":1}""", JsonValueKind.Object)]
        [InlineData("""[{"id":1}]""", JsonValueKind.Array)]
        public void RawResponseConverter_PreservesArbitraryJson(
            string json,
            JsonValueKind expectedKind)
        {
            var response = JsonSerializer.Deserialize<RawDynamicReportResponse>(json);

            Assert.NotNull(response);
            Assert.Equal(expectedKind, response.Root.ValueKind);
        }
    }
}
