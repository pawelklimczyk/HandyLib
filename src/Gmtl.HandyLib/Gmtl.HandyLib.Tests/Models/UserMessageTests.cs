using Gmtl.HandyLib.Models;
using Xunit;

namespace Gmtl.HandyLib.Tests.Models
{
    public class UserMessageTests
    {
        [Fact]
        public void CreateInfo_keepsMessageAndTitleInPlace()
        {
            var userMessage = UserMessage.CreateInfo("the message", "the title");

            Assert.Equal("the message", userMessage.Message);
            Assert.Equal("the title", userMessage.Title);
            Assert.Equal(UserMessageType.Info, userMessage.Type);
        }

        [Fact]
        public void CreateSuccess_keepsMessageAndTitleInPlace()
        {
            var userMessage = UserMessage.CreateSuccess("the message", "the title");

            Assert.Equal("the message", userMessage.Message);
            Assert.Equal("the title", userMessage.Title);
            Assert.Equal(UserMessageType.Success, userMessage.Type);
        }

        [Fact]
        public void CreateWarning_keepsMessageAndTitleInPlace()
        {
            var userMessage = UserMessage.CreateWarning("the message", "the title");

            Assert.Equal("the message", userMessage.Message);
            Assert.Equal("the title", userMessage.Title);
            Assert.Equal(UserMessageType.Warning, userMessage.Type);
        }

        [Fact]
        public void CreateError_keepsMessageAndTitleInPlace()
        {
            var userMessage = UserMessage.CreateError("the message", "the title");

            Assert.Equal("the message", userMessage.Message);
            Assert.Equal("the title", userMessage.Title);
            Assert.Equal(UserMessageType.Error, userMessage.Type);
        }

        [Fact]
        public void CreateError_withMessageOnly_setsMessageAndLeavesTitleEmpty()
        {
            var userMessage = UserMessage.CreateError("Bad input");

            Assert.Equal("Bad input", userMessage.Message);
            Assert.Equal(string.Empty, userMessage.Title);
        }

        [Fact]
        public void Create_defaultsToInfo()
        {
            var userMessage = UserMessage.Create("the message", "the title");

            Assert.Equal("the message", userMessage.Message);
            Assert.Equal("the title", userMessage.Title);
            Assert.Equal(UserMessageType.Info, userMessage.Type);
        }
    }
}
