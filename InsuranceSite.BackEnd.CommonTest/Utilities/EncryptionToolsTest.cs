using Xunit;


using InsuranceSite.BackEnd.Common.Utilities.Converters;

public class EncryptionToolsTest
{
    private const string TestEncryptionKey = "xfPkIXQsypos6PFshnVHlL+bSZrkEePQ1pigBvGMcfg=";

    public EncryptionToolsTest()
    {
        Environment.SetEnvironmentVariable("APIINSIGHTHUB_ENCRYPTION_KEY", TestEncryptionKey);
    }

    [Fact]
    public void EncryptData_ValidInput_ReturnsEncryptedString()
    {
        // Arrange
        string input = "Bb!$#56s#db09%D";

        // Act
        string encryptedString = EncryptionTools.EncryptData(input);

        // Assert
        Assert.NotEmpty(encryptedString);
        Assert.NotEqual(input, encryptedString);
    }

    [Fact]
    public void DecryptData_ValidInput_ReturnsDecryptedString()
    {
        // Arrange
        string input = "Hello, World!";

        string encryptedString = EncryptionTools.EncryptData(input);

        // Act
        string decryptedString = EncryptionTools.DecryptData(encryptedString);

        // Assert
        Assert.NotEmpty(decryptedString);
    }

    [Fact]
    public void EncryptData_NullInput_ThrowsArgumentNullException()
    {
        // Act and Assert
        Assert.Throws<ArgumentNullException>(() => EncryptionTools.EncryptData(null!));
    }

    [Fact]
    public void DecryptData_NullInput_ThrowsArgumentNullException()
    {
        // Act and Assert
        Assert.Throws<ArgumentNullException>(() => EncryptionTools.DecryptData(null!));
    }

    [Fact]
    public void EncryptData_EmptyInput_ReturnsEmptyString()
    {
        // Arrange
        string input = string.Empty;


        //act and Assert
        Assert.Throws<ArgumentNullException>(() => EncryptionTools.EncryptData(input));
    }

    [Fact]
    public void DecryptData_EmptyInput_ReturnsEmptyString()
    {
        // Act and Assert
        Assert.Throws<ArgumentNullException>(() => EncryptionTools.DecryptData(string.Empty));
    }
}
