using Gmtl.HandyLib.Validators;
using Xunit;

namespace Gmtl.HandyLib.Tests.Validators
{
    public class HLBankValidatorTests
    {
        [Theory]
        [InlineData("61109010140000071219812874")]
        [InlineData("61 1090 1014 0000 0712 1981 2874")]
        [InlineData("04000000000000000000000000000000")]
        public void HLBankValidator_shouldBeValidBankAccountNumber(string input)
        {
            Assert.True(HLBankValidator.IsValidBankAccountNumber(input));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("6110901014000007121981287")]
        [InlineData("611090101400000712198128749")]
        [InlineData("00109010140000071219812874")]
        [InlineData("6110901014000007121981287A")]
        [InlineData("PL61109010140000071219812874")]
        [InlineData("02000000000000000000000000000000")]
        public void HLBankValidator_shouldBeInvalidBankAccountNumber(string input)
        {
            Assert.False(HLBankValidator.IsValidBankAccountNumber(input));
        }
    }
}