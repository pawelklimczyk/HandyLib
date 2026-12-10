using System;
using System.Linq;
using NUnit.Framework;

namespace Gmtl.HandyLib.Tests
{
    [TestFixture]
    public class HLRandomizerDistributionTests
    {
        [Test]
        public void RandomDouble_NextMinMax_ShouldNotOnlyReturnBounds()
        {
            var values = Enumerable.Range(0, 1000).Select(_ => HLRandomizer.RandomDouble.Next(0d, 10d)).ToList();

            Assert.Greater(values.Distinct().Count(), 2);
            Assert.IsTrue(values.All(v => v >= 0 && v <= 10));
            Assert.IsTrue(values.All(v => v == Math.Round(v)), "precision 0 should yield whole numbers");
        }

        [Test]
        public void RandomDouble_NextWithPrecision_ShouldRoundScaledValue()
        {
            var values = Enumerable.Range(0, 500).Select(_ => HLRandomizer.RandomDouble.Next(0d, 1000d, 2)).ToList();

            Assert.IsTrue(values.All(v => v >= 0 && v <= 1000));
            Assert.IsTrue(values.All(v => Math.Abs(v - Math.Round(v, 2)) < 1e-9), "values should have at most 2 decimals");
            Assert.IsTrue(values.Any(v => v != Math.Round(v)), "precision 2 should produce fractional values");
        }

        [Test]
        public void RandomString_NextMinMax_ShouldBeUniformlyDistributedInLength()
        {
            var lengths = Enumerable.Range(0, 2000).Select(_ => HLRandomizer.RandomString.Next(1, 100).Length).ToList();

            // Expected mean of uniform [1,100] is 50.5; the old code re-rolled the bound every iteration (~12).
            Assert.That(lengths.Average(), Is.InRange(40d, 61d));
            Assert.IsTrue(lengths.All(l => l >= 1 && l <= 100));
        }
    }
}
