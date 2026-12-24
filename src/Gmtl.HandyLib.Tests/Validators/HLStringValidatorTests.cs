using Gmtl.HandyLib.Validators;
using Xunit;

namespace Gmtl.HandyLib.Tests.Validators
{
    public class HLStringValidatorTests
    {
        [Theory]
        [InlineData("Just a string without a link", false)]
        [InlineData("Just a string without a link. ok ", false)]
        [InlineData("", false)]
        [InlineData("https://", false)]
        [InlineData("https://.", false)]
        public void ShouldNotContainWebsiteAddress(string input, bool expected)
        {
            Assert.Equal(expected, input.ContainsWebsiteUrl());
        }

        [Theory]
        [InlineData("[MalformedLink]example.com)", true)]
        [InlineData("example.com", true)]
        [InlineData("https://www.example.com", true)]
        [InlineData("http://example.com", true)]
        [InlineData("https://subdomain.example.com", true)]
        [InlineData("[Link](https://www.example.com)", true)]
        [InlineData("This text contains a link: https://www.example.com in the middle.", true)]
        [InlineData("This text contains a link with subfolder: https://www.example.com/path/test.php in the middle.", true)]
        [InlineData("http://192.168.10.10", true)]
        [InlineData("server at 10.20.30.40 is up", true)]
        public void ShouldContainWebsiteAddress(string input, bool expected)
        {
            Assert.Equal(expected, input.ContainsWebsiteUrl());
        }
    }
}
