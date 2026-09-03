using FluentValidation.TestHelper;

using Application.ExternalApiRequests.Report;
using Application.ExternalApiRequests.Report.InsuranceSite.BackEnd.Application.Validators.ReportValidators;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Validators
{
    public class PolicyEndoReportApiRequestValidatorRound2Tests
    {
        private readonly PolicyEndoReportApiRequestValidator _sut = new();

        private static PolicyEndoReportApiRequest CreateRequest(string from, string to) => new()
        {
            ReportUrl = "reports/policy-endo",
            FromPolicyIssuDate = from,
            ToPolicyIssuDate = to,
            InsuranceLineIds = "1,2"
        };

        [Theory]
        [InlineData("1402/12/29", "1403/01/01", true)]   // toYear > fromYear
        [InlineData("1404/06/01", "1402/01/01", false)]  // toYear < fromYear
        [InlineData("1403/02/10", "1403/06/10", true)]   // same year, toMonth > fromMonth
        [InlineData("1403/06/10", "1403/02/10", false)]  // same year, toMonth < fromMonth
        [InlineData("1403/06/01", "1403/06/20", true)]   // same month, toDay > fromDay
        [InlineData("1403/06/20", "1403/06/01", false)]  // same month, toDay < fromDay
        [InlineData("1403/06/05", "1403/06/05", true)]   // same day
        [InlineData("abcd", "1403/06/05", false)]        // malformed from -> catch/return false
        [InlineData("1403/06/05", "abcd", false)]        // malformed to
        [InlineData("1403/06", "1403/06/05", false)]     // wrong part count
        public void DateRange_Rule_EvaluatesAllBranches(string from, string to, bool expectedValid)
        {
            var result = _sut.Validate(CreateRequest(from, to));

            Assert.Equal(expectedValid, result.IsValid);
        }

        [Fact]
        public void WhitespaceOnlyInsuranceLineIds_IsTreatedAsValid()
        {
            var request = CreateRequest("1403/01/01", "1403/06/30");
            request.InsuranceLineIds = " ";
            var result = _sut.Validate(request);

            Assert.True(result.IsValid);
        }

        [Fact]
        public void WhitespaceOnlyReportUrl_Fails()
        {
            var request = CreateRequest("1403/01/01", "1403/06/30");
            request.ReportUrl = "   ";
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.ReportUrl);
        }

        [Fact]
        public void ReservedKind_IsNotValidated_Passes()
        {
            var request = CreateRequest("1403/01/01", "1403/06/30");
            request.ReservedKind = "anything";

            Assert.True(_sut.Validate(request).IsValid);
        }
    }
}
