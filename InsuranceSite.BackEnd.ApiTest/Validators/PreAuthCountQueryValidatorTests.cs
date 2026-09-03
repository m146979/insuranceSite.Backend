using FluentValidation.TestHelper;

using InsuranceSite.BackEnd.Application.NoneAggregateContributors.Queries.Health.PreAuth;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.Health.PreAuth;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Validators
{
    public class PreAuthCountQueryValidatorTests
    {
        private static PreAuthCountRequest CreateValidRequest() => new()
        {
            FromCreateTime = new DateTime(2026, 1, 1),
            ToCreateTime = new DateTime(2026, 3, 1),
            Interval = 30,
            IntervalType = 0
        };

        private readonly PreAuthCountQueryValidator _sut = new();

        [Fact]
        public void ValidRequest_Passes()
        {
            Assert.True(_sut.Validate(CreateValidRequest()).IsValid);
        }

        [Fact]
        public void FromAfterTo_Fails()
        {
            var request = CreateValidRequest();
            request.FromCreateTime = new DateTime(2026, 4, 1);
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.FromCreateTime);
        }

        [Fact]
        public void FromEqualToTo_Passes()
        {
            var request = CreateValidRequest();
            request.ToCreateTime = request.FromCreateTime;
            Assert.True(_sut.Validate(request).IsValid);
        }

        [Fact]
        public void RangeMoreThanOneYear_Fails()
        {
            var request = CreateValidRequest();
            request.ToCreateTime = request.FromCreateTime!.Value.AddDays(367);
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.ToCreateTime);
        }

        [Fact]
        public void RangeExactlyOneYear_Passes()
        {
            var request = CreateValidRequest();
            request.ToCreateTime = request.FromCreateTime!.Value.AddDays(366);
            Assert.True(_sut.Validate(request).IsValid);
        }

        [Fact]
        public void MissingDates_RangeRuleSkipped()
        {
            var request = CreateValidRequest();
            request.FromCreateTime = null;
            request.ToCreateTime = null;
            request.Interval = 30;
            request.IntervalType = 0;
            Assert.True(_sut.Validate(request).IsValid);
        }

        [Theory]
        [InlineData(null, false)]
        [InlineData(0, false)]
        [InlineData(15, true)]
        [InlineData(59, true)]
        [InlineData(60, false)]
        public void MinutesInterval_ValidatedAccordingly(int? interval, bool expectedValid)
        {
            var request = CreateValidRequest();
            request.Interval = interval;
            request.IntervalType = 0;
            var result = _sut.Validate(request);
            Assert.Equal(expectedValid, result.IsValid);
        }

        [Theory]
        [InlineData(1, true)]
        [InlineData(24, true)]
        [InlineData(25, false)]
        [InlineData(0, false)]
        public void HoursInterval_ValidatedAccordingly(int? interval, bool expectedValid)
        {
            var request = CreateValidRequest();
            request.Interval = interval;
            request.IntervalType = 1;
            var result = _sut.Validate(request);
            Assert.Equal(expectedValid, result.IsValid);
        }

        [Theory]
        [InlineData(1, true)]
        [InlineData(366, true)]
        [InlineData(367, false)]
        public void DaysInterval_ValidatedAccordingly(int? interval, bool expectedValid)
        {
            var request = CreateValidRequest();
            request.Interval = interval;
            request.IntervalType = 2;
            var result = _sut.Validate(request);
            Assert.Equal(expectedValid, result.IsValid);
        }

        [Fact]
        public void UnknownIntervalType_Fails()
        {
            var request = CreateValidRequest();
            request.Interval = 5;
            request.IntervalType = 3;
            var result = _sut.Validate(request);
            Assert.False(result.IsValid);
        }

        [Fact]
        public void NullInterval_Fails()
        {
            var request = CreateValidRequest();
            request.Interval = null;
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.Interval);
        }

        [Fact]
        public void NullIntervalType_Fails()
        {
            var request = CreateValidRequest();
            request.IntervalType = null;
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.IntervalType);
        }
    }
}
