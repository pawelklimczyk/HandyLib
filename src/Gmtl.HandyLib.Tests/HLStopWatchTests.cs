using Xunit;
using System;
using System.Threading;

namespace Gmtl.HandyLib.Tests
{
    public class HLStopWatchTests
    {
        // Upper bounds are intentionally generous (not tight to sleep duration): these tests
        // verify the watcher measures elapsed time, not wall-clock precision. Tight margins
        // flake under CI/JIT/thread-scheduling jitter.
        private const long UpperBoundMs = 5000;

        [Fact]
        public void ShouldUseDefaultKey()
        {
          var key=  HLStopWatch.Start();
            Thread.Sleep(500);
            long elapsed = HLStopWatch.Stop(key);

            Assert.True(elapsed > 0);
            Assert.True(elapsed < UpperBoundMs);
        }

        [Fact]
        public void ShouldUseSpecifiedKey()
        {
            string returnedKey = HLStopWatch.Start("key123");
            Thread.Sleep(500);
            long elapsed = HLStopWatch.Stop(returnedKey);

            Assert.Equal("key123", returnedKey);
            Assert.True(elapsed > 0);
            Assert.True(elapsed < UpperBoundMs);
        }

        [Fact]
        public void ShouldRunTwoWatchersWithDifferentKeys()
        {
            string returnedKey1 = HLStopWatch.Start("key123");
            string returnedKey2 = HLStopWatch.Start("key456");
            Assert.NotEqual(returnedKey1, returnedKey2);

            Thread.Sleep(500);
            long elapsed1 = HLStopWatch.Stop(returnedKey1);

            Thread.Sleep(500);
            long elapsed2 = HLStopWatch.Stop(returnedKey2);

            Assert.True(elapsed1 > 0);
            Assert.True(elapsed1 < UpperBoundMs);
            Assert.True(elapsed2 > elapsed1);
            Assert.True(elapsed2 < UpperBoundMs * 2);
        }

        [Fact]
        public void Elapsed_shouldReturnTimeWithoutStoppingTheWatcher()
        {
            string key = HLStopWatch.Start("elapsed-key");
            try
            {
                Thread.Sleep(100);
                long elapsed = HLStopWatch.Elapsed(key);

                Assert.True(elapsed > 0);
                Assert.True(elapsed < UpperBoundMs);
                Assert.True(HLStopWatch.Elapsed(key) >= elapsed);
            }
            finally
            {
                HLStopWatch.Clean(key);
            }
        }

        [Fact]
        public void Start_withKeyInUse_shouldThrow()
        {
            string key = HLStopWatch.Start("duplicate-key");
            try
            {
                Assert.Throws<Exception>(() => HLStopWatch.Start(key));
            }
            finally
            {
                HLStopWatch.Clean(key);
            }
        }

        [Fact]
        public void Clean_shouldRemoveWatcherSoKeyCanBeReused()
        {
            string key = HLStopWatch.Start("clean-key");

            HLStopWatch.Clean(key);

            Assert.Throws<Exception>(() => HLStopWatch.Elapsed(key));
            Assert.Equal(key, HLStopWatch.Start(key));
            HLStopWatch.Clean(key);
        }

        [Fact]
        public void Clean_withUnknownKey_shouldNotThrow()
        {
            Assert.Null(Record.Exception(() => HLStopWatch.Clean("never-started")));
        }

        [Fact]
        public void Stop_withUnknownKey_shouldThrow()
        {
            Assert.Throws<Exception>(() => HLStopWatch.Stop("never-started"));
        }

        [Fact]
        public void Elapsed_withUnknownKey_shouldThrow()
        {
            Assert.Throws<Exception>(() => HLStopWatch.Elapsed("never-started"));
        }

        [Fact]
        public void Stop_shouldRemoveWatcher()
        {
            string key = HLStopWatch.Start("stop-key");

            HLStopWatch.Stop(key);

            Assert.Throws<Exception>(() => HLStopWatch.Stop(key));
        }

        [Fact]
        public void ShouldRunTwoWatchersWithNoKeys()
        {
            string returnedKey1 = HLStopWatch.Start();
            string returnedKey2 = HLStopWatch.Start();
            Assert.NotEqual(returnedKey1, returnedKey2);

            Thread.Sleep(500);
            long elapsed1 = HLStopWatch.Stop(returnedKey1);

            Thread.Sleep(500);
            long elapsed2 = HLStopWatch.Stop(returnedKey2);

            Assert.True(elapsed1 > 0);
            Assert.True(elapsed1 < UpperBoundMs);
            Assert.True(elapsed2 > elapsed1);
            Assert.True(elapsed2 < UpperBoundMs * 2);
        }
    }
}
