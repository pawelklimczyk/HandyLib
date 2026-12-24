using Gmtl.HandyLib.Validators;
using Xunit;

namespace Gmtl.HandyLib.Tests.Validators
{
    public class HLPolishBusinessValidatorTests
    {
        [Theory]
        [InlineData("1234563218")]
        public void IsValidNIP_shouldReturnTrue_forValidNip(string input)
        {
            Assert.True(HLPolishBusinessValidator.IsValidNIP(input));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("123456789")]
        [InlineData("12345678901")]
        [InlineData("1234563219")]
        [InlineData("0000000030")]
        [InlineData("12345A3218")]
        public void IsValidNIP_shouldReturnFalse_forInvalidNip(string input)
        {
            Assert.False(HLPolishBusinessValidator.IsValidNIP(input));
        }

        [Theory]
        [InlineData("0000000")]
        [InlineData("0000030")]
        [InlineData("000000000")]
        [InlineData("000000030")]
        [InlineData("00000000000000")]
        public void IsValidREGON_shouldReturnTrue_forValidRegon(string input)
        {
            Assert.True(HLPolishBusinessValidator.IsValidREGON(input));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("123456")]
        [InlineData("12345678")]
        [InlineData("1234567890")]
        [InlineData("1234567890123")]
        [InlineData("123456789012345")]
        [InlineData("000000001")]
        [InlineData("12A456789")]
        public void IsValidREGON_shouldReturnFalse_forInvalidRegon(string input)
        {
            Assert.False(HLPolishBusinessValidator.IsValidREGON(input));
        }

        [Theory]
        [InlineData("44051401458")]
        [InlineData("00000000000")]
        public void IsValidPESEL_shouldReturnTrue_forValidPesel(string input)
        {
            Assert.True(HLPolishBusinessValidator.IsValidPESEL(input));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("4405140145")]
        [InlineData("440514014580")]
        [InlineData("44051401459")]
        [InlineData("4405140145A")]
        public void IsValidPESEL_shouldReturnFalse_forInvalidPesel(string input)
        {
            Assert.False(HLPolishBusinessValidator.IsValidPESEL(input));
        }
    }
}