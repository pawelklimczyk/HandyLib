// -------------------------------------------------------------------------------------------------------------------
// <copyright company="Gemotial" file="HLPhoneValidatorTests.cs" project="Gmtl.HandyLib.Tests" date="2021-06-02 18:29">
// 
// </copyright>
// -------------------------------------------------------------------------------------------------------------------

using Gmtl.HandyLib.Validators;
using NUnit.Framework;

namespace Gmtl.HandyLib.Tests.Validators
{
    [TestFixture]
    public class HLPhoneValidatorTests
    {
        [TestCase("500 50505053")]
        [TestCase("5 00 505 0 5053")]
        [TestCase("5 00   505 0   50 53")]
        [TestCase("500 45 34 31")]
        [TestCase("500-45-34-31")]
        [TestCase("+48500-45-34-31")]
        [TestCase("+48500453431")]
        [TestCase("+48 500 453 431")]
        [TestCase("(50) 7 453 431")]
        [TestCase("(+48) 500 453 431")]
        [TestCase("+123456789012345")]         // 15 digits: E.164 maximum
        [TestCase("0048 500 453 431")]         // 00 international prefix
        [TestCase("00 123 456 789 012 345")]   // 00 + 15 digits: prefix does not count toward the limit
        public void HLPhoneValidator_shouldBeValidPhoneNumber(string input)
        {
            Assert.IsTrue(HLPhoneValidator.IsValidPhoneNumber(input));
        }

        [TestCase("test")]
        [TestCase("test@test.com")]
        [TestCase("2134TRT")]
        [TestCase("56666999")]
        [TestCase("1234567890123456")]                          // 16 digits
        [TestCase("+48 500 453 431 123 45")]                     // 16 digits
        [TestCase("00 1234 5678 9012 3456")]                     // 00 + 16 digits
        [TestCase("1111111111111111111111111111111111111111")]   // 40 digits
        [TestCase("\u0665\u0660\u0660\u0664\u0665\u0663\u0664\u0663\u0661")]   // Arabic-Indic digits
        [TestCase("\uFF15\uFF10\uFF10\uFF14\uFF15\uFF13\uFF14\uFF13\uFF11")]   // fullwidth digits
        [TestCase("+48 500 453 \u0664\u0663\u0661")]                                // mixed scripts
        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void HLPhoneValidator_shouldBeInvalidPhoneNumber(string input)
        {
            Assert.IsFalse(HLPhoneValidator.IsValidPhoneNumber(input));
        }
    }
}