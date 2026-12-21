using Gmtl.HandyLib.Randomizer;
using NUnit.Framework;

namespace Gmtl.HandyLib.Tests.Randomizer
{
    /// <summary>
    /// Pins how RandomDouble maps a draw from System.Random onto the requested range, using a fixed draw.
    /// Range-only assertions can't tell a wrong formula from a right one: the clamp to [min, max] hides it.
    /// </summary>
    [TestFixture]
    public class RandomDoubleScalingTests
    {
        [Test]
        public void Next_withoutArguments_returnsDrawInUnitRange()
        {
            var randomDouble = new RandomDouble(new FixedRandom(nextDouble: 0.5));

            Assert.AreEqual(0.5, randomDouble.Next());
        }

        [Test]
        public void Next_withPrecision_scalesDrawUpToIntMaxValue()
        {
            var randomDouble = new RandomDouble(new FixedRandom(nextDouble: 0.5));

            Assert.AreEqual(1073741823.5, randomDouble.Next(1));
        }

        [Test]
        public void Next_withMaxAndPrecision_scalesDrawFromZero()
        {
            var randomDouble = new RandomDouble(new FixedRandom(nextDouble: 0.5));

            Assert.AreEqual(5.0, randomDouble.Next(10.0, 2));
        }

        [TestCase(0.0, 10.0)]
        [TestCase(0.25, 12.5)]
        [TestCase(0.5, 15.0)]
        [TestCase(0.999999, 20.0)]
        public void Next_withNonZeroMin_offsetsScaledDrawByMin(double draw, double expected)
        {
            var randomDouble = new RandomDouble(new FixedRandom(nextDouble: draw));

            Assert.AreEqual(expected, randomDouble.Next(10.0, 20.0, 2));
        }

        [Test]
        public void Next_withNegativeRange_offsetsScaledDrawByMin()
        {
            var randomDouble = new RandomDouble(new FixedRandom(nextDouble: 0.25));

            Assert.AreEqual(-15.0, randomDouble.Next(-20.0, 0.0, 2));
        }
    }
}
