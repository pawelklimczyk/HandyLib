using Gmtl.HandyLib.Randomizer;
using Xunit;

namespace Gmtl.HandyLib.Tests.Randomizer
{
    public class RandomizerEdgeCaseTests
    {
        [Fact]
        public void RandomString_Next_withoutArguments_returnsShortString()
        {
            // Next() used to draw its maximum length from Random.Next(), i.e. up to int.MaxValue characters.
            var randomString = new RandomString(new FixedRandom(next: 1_000_000));

            string value = randomString.Next();

            Assert.InRange(value.Length, 1, RandomString.DefaultMaxLength);
        }

        [Fact]
        public void RandomDouble_Next_withoutArguments_doesNotThrowWhenRandomDrawsZero()
        {
            var randomDouble = new RandomDouble(new FixedRandom(nextDouble: 0));

            double value = randomDouble.Next();

            Assert.InRange(value, 0d, 1d);
        }

        [Fact]
        public void RandomDouble_NextWithPrecision_doesNotThrowWhenRandomDrawsZero()
        {
            var randomDouble = new RandomDouble(new FixedRandom(next: 0, nextDouble: 0));

            double value = randomDouble.Next(2);

            Assert.InRange(value, 0d, (double)int.MaxValue);
        }
    }
}
