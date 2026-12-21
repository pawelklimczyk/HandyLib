// -------------------------------------------------------------------------------------------------------------------
// <copyright company="Gemotial" file="HLPhoneValidatorTests.cs" project="Gmtl.HandyLib.Tests" date="2021-06-02 18:29">
// 
// </copyright>
// -------------------------------------------------------------------------------------------------------------------

using Gmtl.HandyLib.Validators;
using Xunit;

namespace Gmtl.HandyLib.Tests.Validators
{
    public class HLUrlValidatorTests
    {
        [Theory]
        [InlineData("http://onet.pl")]
        [InlineData("https://onet.pl")]
        [InlineData("https://aplikuj.hrlink.pl/aplikacja/Doradca-Finansowy-w-punkcie-kredytowym/43237-131481-33-19b-1647.html")]
        public void HLUrlValidator_shouldBeUrl(string input)
        {
            Assert.True(HLUrlValidator.IsValidUrl(input));
        }

        [Theory]
        [InlineData("test")]
        [InlineData("test@test.com")]
        [InlineData("http/onet.pl")]
        [InlineData("aplikuj.hrlink.pl/aplikacja/Doradca-Finansowy-w-punkcie-kredytowym/43237-131481-33-19b-1647.html")]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void HLUrlValidator_shouldBeInvalidUrl(string input)
        {
            Assert.False(HLUrlValidator.IsValidUrl(input));
        }
    }
}