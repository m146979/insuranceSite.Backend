using FluentValidation.TestHelper;

using InsuranceSite.BackEnd.Application.Common.Validations.EitUsers;
using InsuranceSite.BackEnd.Application.NoneAggregateContributors.ExternalApiRequests.EitUsers;

using Xunit;

namespace InsuranceSite.BackEnd.ApiTest.Validators
{
    public class CreateUserQueryValidatorTests
    {
        private static CreateUserRequest CreateValidRequest() => new()
        {
            UserName = "user.a",
            UserPassword = "Str0ng!Pass",
            RePassword = "Str0ng!Pass",
            AppId = 2
        };

        private readonly CreateUserQueryValidator _sut = new();

        [Fact]
        public void ValidRequest_Passes()
        {
            Assert.True(_sut.Validate(CreateValidRequest()).IsValid);
        }

        [Fact]
        public void EmptyUserName_Fails()
        {
            var request = CreateValidRequest();
            request.UserName = "";
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.UserName);
        }

        [Theory]
        [InlineData("abc")]          // too short
        [InlineData("us er")]        // contains space
        [InlineData("us?er")]        // forbidden char
        [InlineData("us*er")]        // forbidden char
        [InlineData("us/er")]        // forbidden char
        [InlineData("admin")]        // common pattern
        [InlineData("root")]         // common pattern
        [InlineData("Administrator")]
        public void InvalidUserName_Fails(string value)
        {
            var request = CreateValidRequest();
            request.UserName = value;
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.UserName);
        }

        [Fact]
        public void TooLongUserName_Fails()
        {
            var request = CreateValidRequest();
            request.UserName = new string('u', 41);
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.UserName);
        }

        [Fact]
        public void MaxLengthUserName_Passes()
        {
            var request = CreateValidRequest();
            request.UserName = new string('u', 40);
            Assert.True(_sut.Validate(request).IsValid);
        }

        [Fact]
        public void EmptyPassword_Fails()
        {
            var request = CreateValidRequest();
            request.UserPassword = "";
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.UserPassword);
        }

        [Theory]
        [InlineData("Sh0rt!a")]     // 8 chars -> too short
        [InlineData("alllowercase1!")]  // no upper
        [InlineData("ALLUPPERCASE1!")]  // no lower
        [InlineData("NoDigits!Pass")]   // no digit
        [InlineData("NoSpecial1Pass")]  // no symbol
        [InlineData("Password123!")]    // common password
        [InlineData("P@ssw0rd!")]       // common password
        public void InvalidPassword_Fails(string value)
        {
            var request = CreateValidRequest();
            request.UserPassword = value;
            request.RePassword = value;
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.UserPassword);
        }

        [Fact]
        public void PasswordContainingUserName_Fails()
        {
            var request = CreateValidRequest();
            request.UserPassword = "xuser.a1!";
            request.RePassword = "xuser.a1!";
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.UserPassword);
        }

        [Fact]
        public void TooLongPassword_Fails()
        {
            var request = CreateValidRequest();
            var value = new string('a', 63) + "1!";
            request.UserPassword = value;
            request.RePassword = value;
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.UserPassword);
        }

        [Fact]
        public void MismatchedRePassword_Fails()
        {
            var request = CreateValidRequest();
            request.RePassword = "Different1!";
            _sut.TestValidate(request).ShouldHaveValidationErrorFor(x => x.RePassword);
        }

        [Theory]
        [InlineData(0, false)]
        [InlineData(1, true)]
        public void AppId_ValidatedAccordingly(byte value, bool expectedValid)
        {
            var request = CreateValidRequest();
            request.AppId = value;
            var result = _sut.Validate(request);
            Assert.Equal(expectedValid, result.IsValid);
        }
    }
}
