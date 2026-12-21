// -------------------------------------------------------------------------------------------------------------------
// <copyright company="Gemotial" file="HLBase64Tests.cs" project="Gmtl.HandyLib.Tests" date="2016-09-17 12:47">
// 
// </copyright>
// -------------------------------------------------------------------------------------------------------------------

using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLBase64Tests
    {
        [Theory]
        [InlineData("sample test", "c2FtcGxlIHRlc3Q=")]
        [InlineData("1234567890", "MTIzNDU2Nzg5MA==")]
        public void HLBase64_providedSampleText_shouldEncodeIt(string input, string expectedOutput)
        {
            Assert.Equal(expectedOutput, HLBase64.Encode(input));
        }

        [Fact]
        public void HLBase64_shouldEncodeAndDecodeText()
        {
            string text = "Sample text for testing.";
            Assert.Equal(text, HLBase64.Decode(HLBase64.Encode(text)));
        }

        [Theory]
        [InlineData("c2FtcGxlIHRlc3Q=", "sample test")]
        [InlineData("", "")]
        [InlineData("xbzDs8WCdw==", "żółw")]
        public void HLBase64_providedEncodedText_shouldDecodeItAsUtf8(string input, string expectedOutput)
        {
            Assert.Equal(expectedOutput, HLBase64.Decode(input));
        }

        [Fact]
        public void HLBase64_providedInvalidBase64_shouldThrowFormatException()
        {
            Assert.Throws<System.FormatException>(() => HLBase64.Decode("not base64!"));
        }
    }
}