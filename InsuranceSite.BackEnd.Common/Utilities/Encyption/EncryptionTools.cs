using InsuranceSite.BackEnd.Common.Utilities.Converters;

using System.Security.Cryptography;
using System.Text;


namespace InsuranceSite.BackEnd.Common.Utilities.Converters
{
    public static class EncryptionTools
    {
        private const string Key = "xfPkIXQsypos6PFshnVHlL+bSZrkEePQ1pigBvGMcfg=";
        private const string LegacyIv = "LU4NtyzPCTslFb0fLICzyg==";

        public static string EncryptData(string data)
        {
            if (string.IsNullOrEmpty(data))
                throw new ArgumentNullException(nameof(data));

            using var aes = Aes.Create();
            aes.Key = System.Convert.FromBase64String(Key);
            aes.GenerateIV();

            byte[] bytes = Encoding.UTF8.GetBytes(data);
            byte[] encryptedBytes = aes.EncryptCbc(bytes, aes.IV);

            return ConvertTools.ToHexString(aes.IV.Concat(encryptedBytes).ToArray());
        }

        public static string DecryptData(string data)
        {
            if (string.IsNullOrEmpty(data))
                throw new ArgumentNullException(nameof(data));

            byte[] encryptedData = ConvertTools.FromHexString(data);
            if (encryptedData.Length <= 16)
                throw new CryptographicException("Encrypted data is missing its initialization vector.");

            using var aes = Aes.Create();
            aes.Key = System.Convert.FromBase64String(Key);
            byte[] iv = encryptedData[..16];
            byte[] ciphertext = encryptedData[16..];
            byte[] decryptedBytes;
            try
            {
                decryptedBytes = aes.DecryptCbc(ciphertext, iv);
            }
            catch (CryptographicException)
            {
                // Keep existing data readable while callers migrate to randomized IVs.
                decryptedBytes = aes.DecryptCbc(encryptedData, System.Convert.FromBase64String(LegacyIv));
            }

            return Encoding.UTF8.GetString(decryptedBytes);
        }
    }
}
