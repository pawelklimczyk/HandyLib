using Gmtl.HandyLib.Models;
using NUnit.Framework;

namespace Gmtl.HandyLib.Tests.Models
{
    [TestFixture]
    public class UserMessageTests
    {
        [Test]
        public void CreateInfo_keepsMessageAndTitleInPlace()
        {
            var userMessage = UserMessage.CreateInfo("the message", "the title");

            Assert.AreEqual("the message", userMessage.Message);
            Assert.AreEqual("the title", userMessage.Title);
            Assert.AreEqual(UserMessageType.Info, userMessage.Type);
        }

        [Test]
        public void CreateSuccess_keepsMessageAndTitleInPlace()
        {
            var userMessage = UserMessage.CreateSuccess("the message", "the title");

            Assert.AreEqual("the message", userMessage.Message);
            Assert.AreEqual("the title", userMessage.Title);
            Assert.AreEqual(UserMessageType.Success, userMessage.Type);
        }

        [Test]
        public void CreateWarning_keepsMessageAndTitleInPlace()
        {
            var userMessage = UserMessage.CreateWarning("the message", "the title");

            Assert.AreEqual("the message", userMessage.Message);
            Assert.AreEqual("the title", userMessage.Title);
            Assert.AreEqual(UserMessageType.Warning, userMessage.Type);
        }

        [Test]
        public void CreateError_keepsMessageAndTitleInPlace()
        {
            var userMessage = UserMessage.CreateError("the message", "the title");

            Assert.AreEqual("the message", userMessage.Message);
            Assert.AreEqual("the title", userMessage.Title);
            Assert.AreEqual(UserMessageType.Error, userMessage.Type);
        }

        [Test]
        public void CreateError_withMessageOnly_setsMessageAndLeavesTitleEmpty()
        {
            var userMessage = UserMessage.CreateError("Bad input");

            Assert.AreEqual("Bad input", userMessage.Message);
            Assert.AreEqual(string.Empty, userMessage.Title);
        }

        [Test]
        public void Create_defaultsToInfo()
        {
            var userMessage = UserMessage.Create("the message", "the title");

            Assert.AreEqual("the message", userMessage.Message);
            Assert.AreEqual("the title", userMessage.Title);
            Assert.AreEqual(UserMessageType.Info, userMessage.Type);
        }
    }
}
