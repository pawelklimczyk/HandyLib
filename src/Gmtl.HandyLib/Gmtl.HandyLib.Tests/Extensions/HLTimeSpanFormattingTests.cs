using System;
using Gmtl.HandyLib.Extensions;
using Xunit;

namespace Gmtl.HandyLib.Tests.Extensions
{
    public class HLTimeSpanFormattingTests
    {
        [Theory]
        [InlineData(0, 0, 0, 0, "0s")]
        [InlineData(0, 0, 0, 5, "5s")]
        [InlineData(0, 0, 3, 0, "3m 0s")]
        [InlineData(0, 2, 0, 7, "2h 7s")]
        [InlineData(1, 2, 3, 4, "1d 2h 3m 4s")]
        public void ToCustomString_SkipsZeroPartsExceptSeconds(int days, int hours, int minutes, int seconds, string expected)
        {
            Assert.Equal(expected, new TimeSpan(days, hours, minutes, seconds).ToCustomString());
        }
    }
}
