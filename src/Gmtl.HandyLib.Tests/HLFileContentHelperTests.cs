using Xunit;
using Gmtl.HandyLib;

namespace Gmtl.HandyLib.Tests
{
    public class HLFileContentHelperTests
    {
        [Theory]
        [InlineData("application/pdf", "pdf")]
        [InlineData("image/png", "png")]
        [InlineData("image/jpg", "jpg")]
        [InlineData("image/jpeg", "jpeg")]
        [InlineData("application/unknown", null)]
        [InlineData(null, null)]
        [InlineData("", null)]
        public void GetFileExtFromContentType_ReturnsExpected(string contentType, string expected)
        {
            Assert.Equal(expected, HLFileContentHelper.GetFileExtFromContentType(contentType));
        }

        [Theory]
        [InlineData("file.pdf", "application/pdf")]
        [InlineData("image.png", "image/png")]
        [InlineData("photo.jpg", "image/jpg")]
        [InlineData("photo.jpeg", "image/jpeg")]
        [InlineData("unknownfile.abc", "application/octet-stream")]
        [InlineData(null, null)]
        [InlineData("", null)]
        public void GetContentTypeFromFilename_ReturnsExpected(string filename, string expected)
        {
            Assert.Equal(expected, HLFileContentHelper.GetContentTypeFromFilename(filename));
        }
    }
}
