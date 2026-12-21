using Gmtl.HandyLib.Randomizer;
using NUnit.Framework;

namespace Gmtl.HandyLib.Tests.Randomizer
{
    [TestFixture]
    public class RandomizerEdgeCaseTests
    {
        [Test]
        public void RandomString_Next_withoutArguments_returnsShortString()
        {
            // Next() used to draw its maximum length from Random.Next(), i.e. up to int.MaxValue characters.
            var randomString = new RandomString(new FixedRandom(next: 1_000_000));

            string value = randomString.Next();

            Assert.That(value.Length, Is.InRange(1, RandomString.DefaultMaxLength));
        }

        [Test]
        public void RandomDouble_Next_withoutArguments_doesNotThrowWhenRandomDrawsZero()
        {
            var randomDouble = new RandomDouble(new FixedRandom(nextDouble: 0));

            double value = randomDouble.Next();

            Assert.That(value, Is.InRange(0d, 1d));
        }

        [Test]
        public void RandomDouble_NextWithPrecision_doesNotThrowWhenRandomDrawsZero()
        {
            var randomDouble = new RandomDouble(new FixedRandom(next: 0, nextDouble: 0));

            double value = randomDouble.Next(2);

            Assert.That(value, Is.InRange(0d, (double)int.MaxValue));
        }
    }
}
