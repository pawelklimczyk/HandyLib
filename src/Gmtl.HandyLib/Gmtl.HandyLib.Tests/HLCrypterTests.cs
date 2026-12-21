using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLCrypterTests
    {
        [Fact]
        public void EncryptString_ThenDecryptString_ShouldReturnOriginalText()
        {
            const string plainText = "Hello, HandyLib!";

            string encrypted = HLCrypter.EncryptString(plainText);
            string decrypted = HLCrypter.DecryptString(encrypted);

            Assert.NotEqual(plainText, encrypted);
            Assert.Equal(plainText, decrypted);
        }

        [Fact]
        public void EncryptString_CalledTwiceWithSameInput_ShouldProduceDifferentCipherText()
        {
            const string plainText = "same input";

            string encryptedFirst = HLCrypter.EncryptString(plainText);
            string encryptedSecond = HLCrypter.EncryptString(plainText);

            Assert.NotEqual(encryptedFirst, encryptedSecond);
        }

        [Fact]
        public void DecryptString_WithInvalidCipherText_ShouldReturnEmptyString()
        {
            string result = HLCrypter.DecryptString("not-a-valid-base64-cipher-text");

            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void SetEntropy_WithDifferentSeed_ShouldPreventDecryptionOfPreviouslyEncryptedText()
        {
            const string plainText = "seed sensitive text";

            HLCrypter.SetEntropy("seed-one");
            string encrypted = HLCrypter.EncryptString(plainText);

            HLCrypter.SetEntropy("seed-two");
            string decrypted = HLCrypter.DecryptString(encrypted);

            Assert.Equal(string.Empty, decrypted);

            HLCrypter.SetEntropy("seed-one");
            Assert.Equal(plainText, HLCrypter.DecryptString(encrypted));
        }
    }
}
