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
    }
}