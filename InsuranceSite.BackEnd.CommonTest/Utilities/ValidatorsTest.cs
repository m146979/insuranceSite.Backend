using Xunit;

using InsuranceSite.BackEnd.Common.Validators;

namespace InsuranceSite.BackEnd.CommonTest.Utilities
{
    public class ValidatorsTest
    {
        [Theory]
        [InlineData("user@example.com", true)]
        [InlineData("first.last+tag@sub.domain.co", true)]
        [InlineData("a@b.co", true)]
        [InlineData("not-an-email", false)]
        [InlineData("missing@domain", false)]
        [InlineData("@nope.com", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void IsValidEmail_ReturnsExpected(string? email, bool expected)
        {
            Assert.Equal(expected, EmailValidator.IsValidEmail(email!));
        }

        [Theory]
        // IsValidEmailSimple only checks for '@' and a '.' after it (loose, by design).
        [InlineData("user@example.com", true)]
        [InlineData("user@domain.co", true)]
        [InlineData("noatsign", false)]
        [InlineData("user@domain", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void IsValidEmailSimple_ReturnsExpected(string? email, bool expected)
        {
            Assert.Equal(expected, EmailValidator.IsValidEmailSimple(email!));
        }

        [Theory]
        [InlineData("user@example.com", true)]
        [InlineData("a@b.co", true)]
        // A 200-char address is a valid email but the length check (<=254) still passes.
        [InlineData("this.email.is.way.too.long.to.be.valid.because.it.exceeds.the.maximum.allowed.length.of.two.hundred.and.fifty.four.characters.aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa@x.com", true)]
        [InlineData("not-an-email", false)]
        [InlineData("", false)]
        public void IsValidEmailWithLengthCheck_RespectsLength(string? email, bool expected)
        {
            Assert.Equal(expected, EmailValidator.IsValidEmailWithLengthCheck(email!));
        }

        [Theory]
        [InlineData("09123456789", true)]
        [InlineData("+989123456789", true)]
        [InlineData("00989123456789", true)]
        [InlineData("0912 345 6789", true)]
        [InlineData("1234567890", false)]
        [InlineData("091234567", false)]
        [InlineData("+981234567890", false)]
        [InlineData("09(123)-456-7890", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void IsValidIranianPhoneNumber_ReturnsExpected(string? phoneNumber, bool expected)
        {
            Assert.Equal(expected, PhoneNumberValidator.IsValidIranianPhoneNumber(phoneNumber!));
        }
    }
}
