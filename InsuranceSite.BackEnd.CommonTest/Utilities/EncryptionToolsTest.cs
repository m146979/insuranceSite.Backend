using Xunit;

using InsuranceSite.BackEnd.Common.Utilities.Converters;

namespace InsuranceSite.BackEnd.CommonTest.Utilities
{
    public class EncryptionToolsTest
    {
        [Fact]
        public void Encrypt_ThenDecrypt_RoundTrips()
        {
            const string plain = "auth-token-12345";
            var cipher = EncryptionTools.EncryptData(plain);
            Assert.NotEqual(plain, cipher);
            Assert.Equal(plain, EncryptionTools.DecryptData(cipher));
        }

        [Fact]
        public void Encrypt_GeneratesRandomizedIv_EachCallDiffers()
        {
            var a = EncryptionTools.EncryptData("same-input");
            var b = EncryptionTools.EncryptData("same-input");
            Assert.NotEqual(a, b);
            Assert.Equal("same-input", EncryptionTools.DecryptData(a));
            Assert.Equal("same-input", EncryptionTools.DecryptData(b));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void EncryptData_NullOrEmpty_Throws(string input)
        {
            Assert.Throws<System.ArgumentNullException>(() => EncryptionTools.EncryptData(input!));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void DecryptData_NullOrEmpty_Throws(string input)
        {
            Assert.Throws<System.ArgumentNullException>(() => EncryptionTools.DecryptData(input!));
        }

        [Fact]
        public void DecryptData_TooShort_ThrowsCryptographicException()
        {
            Assert.Throws<System.Security.Cryptography.CryptographicException>(() => EncryptionTools.DecryptData("0011"));
        }
    }
}
