using System;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLGeoTests
    {
        [Fact]
        public void GetDistanceKm_SameCoordinates_ShouldReturnZero()
        {
            double distance = HLGeo.GetDistanceKm(52.2297, 21.0122, 52.2297, 21.0122);

            Assert.Equal(0, distance, tolerance: 0.0001);
        }

        [Fact]
        public void GetDistanceKm_WarsawToKrakow_ShouldReturnKnownApproximateDistance()
        {
            // Warsaw (52.2297, 21.0122) to Krakow (50.0647, 19.9450) is ~252 km
            double distance = HLGeo.GetDistanceKm(52.2297, 21.0122, 50.0647, 19.9450);

            Assert.Equal(252, distance, tolerance: 5);
        }

        [Fact]
        public void ToRadians_Zero_ShouldReturnZero()
        {
            Assert.Equal(0, HLGeo.ToRadians(0), tolerance: 0.0001);
        }

        [Fact]
        public void ToRadians_180Degrees_ShouldReturnPi()
        {
            Assert.Equal(Math.PI, HLGeo.ToRadians(180), tolerance: 0.0001);
        }

        [Fact]
        public void ToRadians_360Degrees_ShouldReturnTwoPi()
        {
            Assert.Equal(2 * Math.PI, HLGeo.ToRadians(360), tolerance: 0.0001);
        }
    }
}
