// -------------------------------------------------------------------------------------------------------------------
// <copyright company="Gemotial" file="HLPhoneValidatorTests.cs" project="Gmtl.HandyLib.Tests" date="2021-06-02 18:29">
// 
// </copyright>
// -------------------------------------------------------------------------------------------------------------------

using Gmtl.HandyLib.Validators;
using Xunit;

namespace Gmtl.HandyLib.Tests.Validators
{
    public class HLPhoneValidatorTests
    {
        [Theory]
        [InlineData("500 50505053")]
        [InlineData("5 00 505 0 5053")]
        [InlineData("5 00   505 0   50 53")]
        [InlineData("500 45 34 31")]
        [InlineData("500-45-34-31")]
        [InlineData("+48500-45-34-31")]
        [InlineData("+48500453431")]
        [InlineData("+48 500 453 431")]
        [InlineData("(50) 7 453 431")]
        [InlineData("(+48) 500 453 431")]
        [InlineData("+123456789012345")]         // 15 digits: E.164 maximum
        [InlineData("0048 500 453 431")]         // 00 international prefix
        [InlineData("00 123 456 789 012 345")]   // 00 + 15 digits: prefix does not count toward the limit
        public void HLPhoneValidator_shouldBeValidPhoneNumber(string input)
        {
            Assert.True(HLPhoneValidator.IsValidPhoneNumber(input));
        }

        [Theory]
        [InlineData("test")]
        [InlineData("test@test.com")]
        [InlineData("2134TRT")]
        [InlineData("56666999")]
        [InlineData("1234567890123456")]                          // 16 digits
        [InlineData("+48 500 453 431 123 45")]                     // 16 digits
        [InlineData("00 1234 5678 9012 3456")]                     // 00 + 16 digits
        [InlineData("1111111111111111111111111111111111111111")]   // 40 digits
        [InlineData("\u0665\u0660\u0660\u0664\u0665\u0663\u0664\u0663\u0661")]   // Arabic-Indic digits
        [InlineData("\uFF15\uFF10\uFF10\uFF14\uFF15\uFF13\uFF14\uFF13\uFF11")]   // fullwidth digits
        [InlineData("+48 500 453 \u0664\u0663\u0661")]                                // mixed scripts
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void HLPhoneValidator_shouldBeInvalidPhoneNumber(string input)
        {
            Assert.False(HLPhoneValidator.IsValidPhoneNumber(input));
        }
    }
}