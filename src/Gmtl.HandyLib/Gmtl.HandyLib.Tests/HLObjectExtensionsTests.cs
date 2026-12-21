using Gmtl.HandyLib.Extensions;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLObjectExtensionsTests
    {
        [Fact]
        public void ShouldListAllPropertiesAndTheirValues()
        {
            //Arrange
            TestClass obj = new TestClass {IntValue = 123, StringValue = "strVal"};

            //Act
            string result = obj.PropertyList();

            //Assert
            Assert.Contains("123", result);
            Assert.Contains("IntValue", result);
            Assert.Contains("strVal", result);
            Assert.Contains("StringValue", result);
        }

        class TestClass
        {
            public int IntValue { get; set; }
            public string StringValue { get; set; }
        }
    }
}