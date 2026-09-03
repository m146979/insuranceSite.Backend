using FluentValidation.TestHelper;

using Application.ExternalApiRequests.Report;
using Application.ExternalApiRequests.Report.InsuranceSite.BackEnd.Application.Validators.ReportValidators;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Validators
{
    public class PolicyEndoReportApiRequestValidatorTests
    {
        private static PolicyEndoReportApiRequest CreateValidRequest() => new()
        {
            ReportUrl = "reports/policy-endo",
            FromPolicyIssuDate = "1403/01/01",
            ToPolicyIssuDate = "1403/06/30",
            InsuranceLineIds = "1,2,3",
            ClientAppInfoId = 5,
            HasCollectionCondition = 1
        };

        private readonly PolicyEndoReportApiRequestValidator _sut = new();

        [Fact]
        public void ValidRequest_Passes()
        {
            var result = _sut.Validate(CreateValidRequest());
            Assert.True(result.IsValid);
        }

        [Fact]
        public void EmptyReportUrl_Fails()
        {
            var request = CreateValidRequest();
            request.ReportUrl = "";
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.ReportUrl);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void EmptyFromDate_Fails(string? value)
        {
            var request = CreateValidRequest();
            request.FromPolicyIssuDate = value!;
            var result = _sut.TestValidate(request);
            result.ShouldHaveValidationErrorFor(x => x.FromPolicyIssuDate);
        }

        [Fact]
        public void EmptyToDate_Fails()
        {
            var request = CreateValidRequest();
            request.ToPolicyIssuDate = "";
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.ToPolicyIssuDate);
        }

        [Theory]
        [InlineData("1300/13/01")]  // invalid month
        [InlineData("1200/01/01")]  // year out of range
        [InlineData("1403/01/32")]  // day out of range
        [InlineData("abcd")]        // not a date at all
        public void InvalidFromDate_Fails(string value)
        {
            var request = CreateValidRequest();
            request.FromPolicyIssuDate = value;
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.FromPolicyIssuDate);
        }

        [Fact]
        public void InvalidToDate_Fails()
        {
            var request = CreateValidRequest();
            request.ToPolicyIssuDate = "1403/13/40";
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.ToPolicyIssuDate);
        }

        [Fact]
        public void PersianDigits_Accepted()
        {
            var request = CreateValidRequest();
            request.FromPolicyIssuDate = "\u06F1\u06F4\u06F0\u06F3/01/01";
            request.ToPolicyIssuDate = "\u06F1\u06F4\u06F0\u06F3/06/30";
            var result = _sut.Validate(request);
            Assert.True(result.IsValid);
        }

        [Fact]
        public void ToDateBeforeFromDate_Fails()
        {
            var request = CreateValidRequest();
            request.FromPolicyIssuDate = "1403/06/10";
            request.ToPolicyIssuDate = "1402/05/01";
            var result = _sut.Validate(request);
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("بعد از"));
        }

        [Fact]
        public void ToDateSameDayAsFromDate_Passes()
        {
            var request = CreateValidRequest();
            request.FromPolicyIssuDate = "1403/06/10";
            request.ToPolicyIssuDate = "1403/06/10";
            var result = _sut.Validate(request);
            Assert.True(result.IsValid);
        }

        [Fact]
        public void SameYearSmallerToMonth_Fails()
        {
            var request = CreateValidRequest();
            request.FromPolicyIssuDate = "1403/06/01";
            request.ToPolicyIssuDate = "1403/02/01";
            Assert.False(_sut.Validate(request).IsValid);
        }

        [Fact]
        public void SameYearSameMonthSmallerToDay_Fails()
        {
            var request = CreateValidRequest();
            request.FromPolicyIssuDate = "1403/06/05";
            request.ToPolicyIssuDate = "1403/06/01";
            Assert.False(_sut.Validate(request).IsValid);
        }

        [Theory]
        [InlineData(null, true)]
        [InlineData("", true)]
        [InlineData("1,2,3", true)]
        [InlineData("\u06F1,\u06F2", true)]
        [InlineData("1", true)]
        [InlineData("1, a ,2", false)]
        [InlineData("1,x,2", false)]
        [InlineData("1,,2", false)]
        public void InsuranceLineIds_ValidatedAccordingly(string? value, bool expectedValid)
        {
            var request = CreateValidRequest();
            request.InsuranceLineIds = value!;
            var result = _sut.Validate(request);
            Assert.Equal(expectedValid, result.IsValid);
        }

        [Theory]
        [InlineData(null, true)]
        [InlineData(5, true)]
        [InlineData(0, false)]
        [InlineData(-1, false)]
        public void ClientAppInfoId_ValidatedAccordingly(int? value, bool expectedValid)
        {
            var request = CreateValidRequest();
            request.ClientAppInfoId = value;
            var result = _sut.Validate(request);
            Assert.Equal(expectedValid, result.IsValid);
        }

        [Theory]
        [InlineData(null, true)]
        [InlineData(0, true)]
        [InlineData(1, true)]
        [InlineData(2, false)]
        public void HasCollectionCondition_ValidatedAccordingly(int? value, bool expectedValid)
        {
            var request = CreateValidRequest();
            request.HasCollectionCondition = value.HasValue ? (short)value.Value : (short?)null;
            var result = _sut.Validate(request);
            Assert.Equal(expectedValid, result.IsValid);
        }
    }
}
