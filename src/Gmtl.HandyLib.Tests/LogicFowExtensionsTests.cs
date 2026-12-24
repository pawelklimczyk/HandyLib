using Gmtl.HandyLib.Extensions;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class LogicFowExtensionsTests
    {
        private bool DummyAction(bool returnValue)
        {
            return returnValue;
        }

        [Fact]
        public void TestFalseWithNoState()
        {
            bool trueCalled = false, falseCalled = false, alwaysCalled = false;
            var result = DummyAction(false);

            result
                .True(() => { trueCalled = true; })
                .False(() => { falseCalled = true; })
                .Always(() => { alwaysCalled = true; });

            Assert.True(falseCalled);
            Assert.False(trueCalled);
            Assert.True(alwaysCalled);
        }

        [Fact]
        public void TestFalseWithState()
        {
            bool trueCalled = false, falseCalled = false, alwaysCalled = false;
            var result = DummyAction(false);
            var state = new object();

            result
                .True(state, s => { trueCalled = true; })
                .False(state, s => { falseCalled = true; })
                .Always(state, s => { alwaysCalled = true; });

            Assert.True(falseCalled);
            Assert.False(trueCalled);
            Assert.True(alwaysCalled);
        }

        [Fact]
        public void TestTrueWithNoState()
        {
            bool trueCalled = false, falseCalled = false, alwaysCalled = false;
            var result = DummyAction(true);

            result
                .True(() => { trueCalled = true; })
                .False(() => { falseCalled = true; })
                .Always(() => { alwaysCalled = true; });

            Assert.True(trueCalled);
            Assert.False(falseCalled);
            Assert.True(alwaysCalled);
        }

        [Fact]
        public void TestTrueWithState()
        {
            bool trueCalled = false, falseCalled = false, alwaysCalled = false;
            var result = DummyAction(true);
            var state = new object();

            result
                .True(state, s => { trueCalled = true; })
                .False(state, s => { falseCalled = true; })
                .Always(state, s => { alwaysCalled = true; });

            Assert.True(trueCalled);
            Assert.False(falseCalled);
            Assert.True(alwaysCalled);
        }
    }
}