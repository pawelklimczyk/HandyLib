using Xunit;
using Gmtl.HandyLib.Extensions;
using System.Linq;

namespace Gmtl.HandyLib.Tests.Extensions
{
    public class HLEnumTests
    {

        [Theory]
        [InlineData(TestEnum.Value1, "Value 1")]
        [InlineData(TestEnum.Value100, "Value 100")]
        [InlineData(TestEnum.ValueWithoutDescription, "ValueWithoutDescription")]
        public void HLEnumTests_providedEnumDescription_shouldBeValid(TestEnum val, string expectedOutput)
        {
            string actualOutput = val.GetDescription();
            Assert.Equal(actualOutput, expectedOutput);
        }

        [Fact]
        public void HLEnumTests_shouldGetListOfValues()
        {
            var output = HLEnumExtensions.GetValues<TestEnum>().ToList();
            Assert.Equal(3, output.Count);
            Assert.Contains(TestEnum.Value1, output);
            Assert.Contains(TestEnum.Value100, output);
            Assert.Contains(TestEnum.ValueWithoutDescription, output);
        }
    }

    public enum TestEnum
    {
        [System.ComponentModel.Description("Value 1")]
        Value1 = 1,
        [System.ComponentModel.Description("Value 100")]
        Value100 = 100,
        ValueWithoutDescription = -1
    }
}
