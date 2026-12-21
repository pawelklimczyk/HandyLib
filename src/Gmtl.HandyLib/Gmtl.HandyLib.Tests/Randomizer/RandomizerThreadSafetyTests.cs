using System;
using System.Linq;
using System.Threading.Tasks;
using Gmtl.HandyLib.Randomizer;
using NUnit.Framework;

namespace Gmtl.HandyLib.Tests.Randomizer
{
    /// <summary>
    /// System.Random is not thread-safe: concurrent calls corrupt its state and it degenerates to returning 0.
    /// The randomizers share one Random across threads, so they must serialize access to it.
    /// A seeded Random is used because it takes the legacy algorithm on every runtime, the one that degenerates.
    /// </summary>
    [TestFixture]
    public class RandomizerThreadSafetyTests
    {
        private const int Threads = 16;
        private const int CallsPerThread = 50_000;

        [Test]
        public void RandomString_concurrentUse_doesNotCorruptRandom()
        {
            var randomString = new RandomString(new Random(42));

            Parallel.For(0, Threads, new ParallelOptions { MaxDegreeOfParallelism = Threads }, _ =>
            {
                for (int i = 0; i < CallsPerThread; i++)
                {
                    randomString.NextExact(4);
                }
            });

            var afterwards = Enumerable.Range(0, 1000).Select(_ => randomString.NextExact(10)).ToList();
            Assert.That(afterwards.Distinct().Count(), Is.GreaterThan(990), "Random degenerated: " + afterwards[0]);
        }

        [Test]
        public void RandomDouble_concurrentUse_doesNotCorruptRandom()
        {
            var randomDouble = new RandomDouble(new Random(42));

            Parallel.For(0, Threads, new ParallelOptions { MaxDegreeOfParallelism = Threads }, _ =>
            {
                for (int i = 0; i < CallsPerThread; i++)
                {
                    randomDouble.Next(0d, 1d, 10);
                    randomDouble.Next(0, 1_000_000);
                }
            });

            var afterwards = Enumerable.Range(0, 1000).Select(_ => randomDouble.Next(0, int.MaxValue)).ToList();
            Assert.That(afterwards.Distinct().Count(), Is.GreaterThan(990), "Random degenerated: " + afterwards[0]);
        }
    }
}
