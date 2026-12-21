// -------------------------------------------------------------------------------------------------------------------
// <copyright company="Gemotial" file="HLEmailValidatorTests.cs" project="Gmtl.HandyLib.Tests" date="2020-01-24 18:29">
// 
// </copyright>
// -------------------------------------------------------------------------------------------------------------------

using Gmtl.HandyLib.Validators;
using Xunit;

namespace Gmtl.HandyLib.Tests.Validators
{
    public class HLEmailValidatorTests
    {
        [Theory]
        [InlineData("test@test.com")]
        [InlineData("TEST.TEST+tag@example.co.uk")]
        [InlineData("user_name-123@example-domain.org")]
        [InlineData("  test@test.com  ")]
        [InlineData("zażółć@example.pl")]
        public void HLEmailValidator_shouldBeValidEmail(string input)
        {
            Assert.True(HLEmailValidator.IsValidEmail(input));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("test")]
        [InlineData("test@test")]
        [InlineData("test@.com")]
        [InlineData("test@@test.com")]
        [InlineData("test test@test.com")]
        public void HLEmailValidator_shouldBeInvalidEmail(string input)
        {
            Assert.False(HLEmailValidator.IsValidEmail(input));
        }
    }
}