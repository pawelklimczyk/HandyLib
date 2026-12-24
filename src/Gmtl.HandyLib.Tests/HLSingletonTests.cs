using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLSingletonTests
    {
        [Fact]
        public void Instance_CalledMultipleTimes_ShouldReturnSameInstance()
        {
            var first = SingletonItem.Instance;
            var second = SingletonItem.Instance;

            Assert.Same(first, second);
        }

        [Fact]
        public void Instance_ShouldBeUsableAndPersistStateAcrossAccesses()
        {
            SingletonItem.Instance.Value = "set once";

            Assert.Equal("set once", SingletonItem.Instance.Value);
        }

        public class SingletonItem : HLSingleton<SingletonItem>
        {
            public string Value { get; set; }
        }
    }
}
