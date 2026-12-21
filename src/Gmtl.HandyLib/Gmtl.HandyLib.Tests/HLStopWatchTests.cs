using NUnit.Framework;
using System;
using System.Threading;

namespace Gmtl.HandyLib.Tests
{
    [TestFixture]
    public class HLStopWatchTests
    {
        // Upper bounds are intentionally generous (not tight to sleep duration): these tests
        // verify the watcher measures elapsed time, not wall-clock precision. Tight margins
        // flake under CI/JIT/thread-scheduling jitter.
        private const long UpperBoundMs = 5000;

        [Test]
        public void ShouldUseDefaultKey()
        {
          var key=  HLStopWatch.Start();
            Thread.Sleep(500);
            long elapsed = HLStopWatch.Stop(key);

            Assert.Greater(elapsed, 0);
            Assert.Less(elapsed, UpperBoundMs);
        }

        [Test]
        public void ShouldUseSpecifiedKey()
        {
            string returnedKey = HLStopWatch.Start("key123");
            Thread.Sleep(500);
            long elapsed = HLStopWatch.Stop(returnedKey);

            Assert.AreEqual(returnedKey, "key123");
            Assert.Greater(elapsed, 0);
            Assert.Less(elapsed, UpperBoundMs);
        }

        [Test]
        public void ShouldRunTwoWatchersWithDifferentKeys()
        {
            string returnedKey1 = HLStopWatch.Start("key123");
            string returnedKey2 = HLStopWatch.Start("key456");
            Assert.AreNotEqual(returnedKey1, returnedKey2);

            Thread.Sleep(500);
            long elapsed1 = HLStopWatch.Stop(returnedKey1);

            Thread.Sleep(500);
            long elapsed2 = HLStopWatch.Stop(returnedKey2);

            Assert.Greater(elapsed1, 0);
            Assert.Less(elapsed1, UpperBoundMs);
            Assert.Greater(elapsed2, elapsed1);
            Assert.Less(elapsed2, UpperBoundMs * 2);
        }

        [Test]
        public void Elapsed_shouldReturnTimeWithoutStoppingTheWatcher()
        {
            string key = HLStopWatch.Start("elapsed-key");
            try
            {
                Thread.Sleep(100);
                long elapsed = HLStopWatch.Elapsed(key);

                Assert.Greater(elapsed, 0);
                Assert.Less(elapsed, UpperBoundMs);
                Assert.GreaterOrEqual(HLStopWatch.Elapsed(key), elapsed, "watcher still running");
            }
            finally
            {
                HLStopWatch.Clean(key);
            }
        }

        [Test]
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

        [Test]
        public void Clean_shouldRemoveWatcherSoKeyCanBeReused()
        {
            string key = HLStopWatch.Start("clean-key");

            HLStopWatch.Clean(key);

            Assert.Throws<Exception>(() => HLStopWatch.Elapsed(key));
            Assert.AreEqual(key, HLStopWatch.Start(key));
            HLStopWatch.Clean(key);
        }

        [Test]
        public void Clean_withUnknownKey_shouldNotThrow()
        {
            Assert.DoesNotThrow(() => HLStopWatch.Clean("never-started"));
        }

        [Test]
        public void Stop_withUnknownKey_shouldThrow()
        {
            Assert.Throws<Exception>(() => HLStopWatch.Stop("never-started"));
        }

        [Test]
        public void Elapsed_withUnknownKey_shouldThrow()
        {
            Assert.Throws<Exception>(() => HLStopWatch.Elapsed("never-started"));
        }

        [Test]
        public void Stop_shouldRemoveWatcher()
        {
            string key = HLStopWatch.Start("stop-key");

            HLStopWatch.Stop(key);

            Assert.Throws<Exception>(() => HLStopWatch.Stop(key));
        }

        [Test]
        public void ShouldRunTwoWatchersWithNoKeys()
        {
            string returnedKey1 = HLStopWatch.Start();
            string returnedKey2 = HLStopWatch.Start();
            Assert.AreNotEqual(returnedKey1, returnedKey2);

            Thread.Sleep(500);
            long elapsed1 = HLStopWatch.Stop(returnedKey1);

            Thread.Sleep(500);
            long elapsed2 = HLStopWatch.Stop(returnedKey2);

            Assert.Greater(elapsed1, 0);
            Assert.Less(elapsed1, UpperBoundMs);
            Assert.Greater(elapsed2, elapsed1);
            Assert.Less(elapsed2, UpperBoundMs * 2);
        }
    }
}
