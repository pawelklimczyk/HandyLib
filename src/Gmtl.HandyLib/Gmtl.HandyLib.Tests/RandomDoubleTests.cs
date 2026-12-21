// -------------------------------------------------------------------------------------------------------------------
// <copyright company="Gemotial" file="RandomDoubleTests.cs" project="Gmtl.HandyLib.Tests" date="2016-09-17 12:54">
// 
// </copyright>
// -------------------------------------------------------------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace Gmtl.HandyLib.Tests
{
    [TestFixture]
    public class RandomDoubleTests
    {
        [TestCase(1, 2)]
        [TestCase(49, 51)]
        public void HLRandomizerDouble_providedMinAndMaxAsIn_shouldGenerateValueInRange(int min, int max)
        {
            var generatedValue = HLRandomizer.RandomDouble.Next(min, max);

            Assert.That(generatedValue, Is.LessThanOrEqualTo(max));
            Assert.That(generatedValue, Is.GreaterThanOrEqualTo(min));
        }

        [Test]
        public void HLRandomizerDoube_generatedValues_shouldBeUnique()
        {
            List<int> values = new List<int>();

            for (int i = 0; i < 1000; i++)
            {
                values.Add(HLRandomizer.RandomDouble.Next(1, 100000000));
            }

            // Checks the generator is not degenerate (constant, short cycle), not that collisions are impossible:
            // 1000 draws from 1e8 values collide at least once ~0.5% of the time (birthday problem), which made
            // an "all distinct" assertion flaky. More than 10 duplicates has a probability of effectively zero.
            int distinct = values.Distinct().Count();
            Assert.That(distinct, Is.GreaterThanOrEqualTo(values.Count - 10));
        }

        [TestCase(1.1, 2.1)]
        [TestCase(49.9999, 51.001)]
        [TestCase(-51.001, -49.9999)]
        public void HLRandomizerDouble_providedMinAndMax_shouldGenerateValueInRange(double min, double max)
        {
            var generatedValue = HLRandomizer.RandomDouble.Next(min, max, 5);

            Assert.That(generatedValue, Is.LessThanOrEqualTo(max));
            Assert.That(generatedValue, Is.GreaterThanOrEqualTo(min));
        }

        [Test]
        public void HLRandomizerDouble_Next_shouldReturnValueBetweenZeroAndOne()
        {
            for (int i = 0; i < 100; i++)
            {
                Assert.That(HLRandomizer.RandomDouble.Next(), Is.InRange(0d, 1d));
            }
        }

        [Test]
        public void HLRandomizerDouble_NextWithPrecision_shouldRoundToPrecision()
        {
            for (int i = 0; i < 100; i++)
            {
                double value = HLRandomizer.RandomDouble.Next(2);

                Assert.That(value, Is.InRange(0d, (double)int.MaxValue));
                Assert.AreEqual(System.Math.Round(value, 2), value);
            }
        }

        [Test]
        public void HLRandomizerDouble_NextWithMaxAndPrecision_shouldStayInRange()
        {
            for (int i = 0; i < 100; i++)
            {
                double value = HLRandomizer.RandomDouble.Next(10.5, 1);

                Assert.That(value, Is.InRange(0d, 10.5));
                Assert.AreEqual(System.Math.Round(value, 1), value);
            }
        }

        [TestCase(5.0, 5.0)]
        [TestCase(6.0, 5.0)]
        public void HLRandomizerDouble_minNotLessThanMax_shouldThrow(double min, double max)
        {
            Assert.Throws<System.ArgumentException>(() => HLRandomizer.RandomDouble.Next(min, max));
        }

        [TestCase(5, 5)]
        [TestCase(6, 5)]
        public void HLRandomizerInt_minNotLessThanMax_shouldThrow(int min, int max)
        {
            Assert.Throws<System.ArgumentException>(() => HLRandomizer.RandomDouble.Next(min, max));
        }
    }
}
