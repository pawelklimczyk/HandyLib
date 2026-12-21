using System;
using System.Linq;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLRandomizerDistributionTests
    {
        [Fact]
        public void RandomDouble_NextMinMax_ShouldNotOnlyReturnBounds()
        {
            var values = Enumerable.Range(0, 1000).Select(_ => HLRandomizer.RandomDouble.Next(0d, 10d)).ToList();

            Assert.True(values.Distinct().Count() > 2);
            Assert.True(values.All(v => v >= 0 && v <= 10));
            Assert.True(values.All(v => v == Math.Round(v)), "precision 0 should yield whole numbers");
        }

        [Fact]
        public void RandomDouble_NextWithPrecision_ShouldRoundScaledValue()
        {
            var values = Enumerable.Range(0, 500).Select(_ => HLRandomizer.RandomDouble.Next(0d, 1000d, 2)).ToList();

            Assert.True(values.All(v => v >= 0 && v <= 1000));
            Assert.True(values.All(v => Math.Abs(v - Math.Round(v, 2)) < 1e-9), "values should have at most 2 decimals");
            Assert.True(values.Any(v => v != Math.Round(v)), "precision 2 should produce fractional values");
        }

        [Fact]
        public void RandomString_NextMinMax_ShouldBeUniformlyDistributedInLength()
        {
            var lengths = Enumerable.Range(0, 2000).Select(_ => HLRandomizer.RandomString.Next(1, 100).Length).ToList();

            // Expected mean of uniform [1,100] is 50.5; the old code re-rolled the bound every iteration (~12).
            Assert.InRange(lengths.Average(), 40d, 61d);
            Assert.True(lengths.All(l => l >= 1 && l <= 100));
        }
    }
}
