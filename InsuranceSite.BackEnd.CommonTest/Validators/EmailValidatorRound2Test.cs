using InsuranceSite.BackEnd.Common.Validators;

using Xunit;

namespace InsuranceSite.BackEnd.CommonTest.Validators
{
    public class EmailValidatorRound2Test
    {
        [Theory]
        [InlineData("user@example.com")]
        [InlineData("first.last@sub.example.co")]
        [InlineData("user+tag@example.io")]
        [InlineData("USER@EXAMPLE.COM")]
        [InlineData("\"quoted.tag!\"@example.com")]
        [InlineData("user@[192.168.1.1]")]
        [InlineData("o'brien@example.ie")]
        public void IsValidEmail_AcceptsValidAddresses(string email)
        {
            Assert.True(EmailValidator.IsValidEmail(email));
        }

        [Theory]
        [InlineData("plainaddress")]
        [InlineData("@missing-local.com")]
        [InlineData("user@")]
        [InlineData("user@@example.com")]
        [InlineData("user@exam ple.com")]
        [InlineData("user@-bad-.com")]
        [InlineData("user@example..com")]
        [InlineData("user name@example.com")]
        [InlineData("user@.com")]
        public void IsValidEmail_RejectsInvalidAddresses(string email)
        {
            Assert.False(EmailValidator.IsValidEmail(email));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void IsValidEmail_NullOrEmpty_ReturnsFalse(string? email)
        {
            Assert.False(EmailValidator.IsValidEmail(email!));
        }

        [Theory]
        [InlineData("user@example.com", true)]
        [InlineData("a@b.c", true)]
        [InlineData("no-at-sign", false)]
        [InlineData("no-dot@example", false)]
        [InlineData("@example.com", false)]
        [InlineData("user@", false)]
        [InlineData("a@b", false)]
        [InlineData("user@exa mple.com", true)] // simple check only looks for "@" and a later "."
        public void IsValidEmailSimple_ChecksBasicShape(string email, bool expected)
        {
            Assert.Equal(expected, EmailValidator.IsValidEmailSimple(email));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void IsValidEmailSimple_NullOrEmpty_ReturnsFalse(string? email)
        {
            Assert.False(EmailValidator.IsValidEmailSimple(email!));
        }

        [Fact]
        public void IsValidEmailWithLengthCheck_UnderLimit_IsValidated()
        {
            var email = "user@" + new string('a', 245) + ".com";
            Assert.Equal(254, email.Length);
            Assert.True(EmailValidator.IsValidEmailWithLengthCheck(email));
        }

        [Fact]
        public void IsValidEmailWithLengthCheck_OverLimit_ReturnsFalse()
        {
            var email = "user@" + new string('a', 250) + ".com";
            Assert.True(email.Length > 254);
            Assert.False(EmailValidator.IsValidEmailWithLengthCheck(email));
        }

        [Fact]
        public void IsValidEmailWithLengthCheck_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => EmailValidator.IsValidEmailWithLengthCheck(null!));
        }
    }
}
