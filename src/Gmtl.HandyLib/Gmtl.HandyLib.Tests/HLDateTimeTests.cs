// -------------------------------------------------------------------------------------------------------------------
// <copyright company="Gemotial" file="HLDateTimeTests.cs" project="Gmtl.HandyLib.Tests" date="2016-09-29 16:29">
// 
// </copyright>
// -------------------------------------------------------------------------------------------------------------------

using System;
using System.Globalization;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLDateTimeTests
    {
        [Theory]
        [InlineData(1454414400, "2016-02-02 12:00:00")]
        [InlineData(946684800, "2000-01-01 00:00:00")]
        [InlineData(1565259922243, "2019-08-08 10:25:22.243")]
        public void HLDateTime_UnixTimestampDateShouldBeConvertedToDateTime(long timestamp, string expectedDate)
        {
            DateTime dateExpected = DateTime.ParseExact(expectedDate, "yyyy-MM-dd HH:mm:ss.FFF", CultureInfo.CurrentCulture);

            var dateConverted = HLDateTime.FromUnixTimestamp(timestamp);

            Assert.Equal(dateConverted, dateExpected);
        }

        [Theory]
        [InlineData("2016-02-02 12:00:01", 1454414401)]
        [InlineData("2000-01-01 00:00:00", 946684800)]
        public void HLDateTime_DateShouldBeConvertedToUnixTimestamp(string date, long expectedTimestamp)
        {
            DateTime dateExpected = DateTime.ParseExact(date, "yyyy-MM-dd HH:mm:ss", CultureInfo.CurrentCulture);

            var actualTimestamp = HLDateTime.ToUnixTimestamp(dateExpected);

            Assert.Equal(actualTimestamp, expectedTimestamp);
        }

        [Theory]
        [InlineData("2016-02-02 12:00:01", "2016-02-02 23:59:59.999")]
        [InlineData("2000-01-01 19:00:30", "2000-01-01 23:59:59.999")]
        public void HLDateTime_DateShouldBeEndOfDay(string date, string expectedDate)
        {
            DateTime dateExpected = DateTime.ParseExact(expectedDate, "yyyy-MM-dd HH:mm:ss.fff", CultureInfo.CurrentCulture);

            var actualTimestamp = DateTime.ParseExact(date, "yyyy-MM-dd HH:mm:ss", CultureInfo.CurrentCulture).ToEndOfDay();

            Assert.Equal(dateExpected, actualTimestamp);
        }

        [Theory]
        [InlineData("2016-02-02 12:00:01", "2016-02-02 00:00:00")]
        [InlineData("2000-01-01 19:00:30", "2000-01-01 00:00:00")]
        public void HLDateTime_DateShouldBeStartOfDay(string date, string expectedDate)
        {
            DateTime dateExpected = DateTime.ParseExact(expectedDate, "yyyy-MM-dd HH:mm:ss", CultureInfo.CurrentCulture);

            var actualTimestamp = DateTime.ParseExact(date, "yyyy-MM-dd HH:mm:ss", CultureInfo.CurrentCulture).ToStartOfDay();

            Assert.Equal(dateExpected, actualTimestamp);
        }

        [Fact]
        public void HLDateTime_DateShouldBeConvertedToUnixTimestampAndBack()
        {
            DateTime startDate = DateTime.ParseExact("2024-05-17 12:34:56", "yyyy-MM-dd HH:mm:ss", CultureInfo.CurrentCulture);

            var actualTimestamp = HLDateTime.ToUnixTimestamp(startDate);
            var endDate = HLDateTime.FromUnixTimestamp(actualTimestamp);

            Assert.Equal(startDate, endDate);
        }

        [Theory]
        [InlineData("2026-05-17 22:00:00", 120, "Teraz")]
        [InlineData("2026-05-17 22:00:00", 0, "Teraz")]
        [InlineData("2026-05-17 22:00:00", -5, "5 minut temu")]
        [InlineData("2026-05-17 22:00:00", -30, "30 minut temu")]
        [InlineData("2026-05-17 22:00:00", -120, "2 godzin temu")]
        [InlineData("2026-05-17 22:00:00", -720, "12 godzin temu")]
        [InlineData("2026-05-17 22:00:00", -1080, "18 godzin temu")]
        [InlineData("2026-05-17 08:00:00", -720, "wczoraj")]
        [InlineData("2026-05-17 12:00:00", -4320, "3 dni temu")]
        [InlineData("2026-05-17 12:00:00", -7200, "5 dni temu")]
        [InlineData("2026-05-17 12:00:00", -10080, "tydzień temu")]
        [InlineData("2026-05-17 12:00:00", -20160, "2 tygodnie temu")]
        [InlineData("2026-05-17 12:00:00", -44640, "ponad miesiąc temu")]
        // Exact threshold boundaries: each threshold is inclusive on the "older" side.
        [InlineData("2026-05-17 22:00:00", -1, "1 minut temu")]
        [InlineData("2026-05-17 22:00:00", -59, "59 minut temu")]
        [InlineData("2026-05-17 22:00:00", -60, "1 godzin temu")]
        [InlineData("2026-05-17 12:00:00", -2880, "2 dni temu")]
        [InlineData("2026-05-17 12:00:00", -43199, "2 tygodnie temu")]
        [InlineData("2026-05-17 12:00:00", -43200, "ponad miesiąc temu")]
        public void HLDateTime_TimeAgoShouldReturnExpectedText(string startDate, int minutesOffset, string expectedText)
        {
            DateTime referenceTime = DateTime.ParseExact(startDate, "yyyy-MM-dd HH:mm:ss", CultureInfo.CurrentCulture);
            var actualText = referenceTime.AddMinutes(minutesOffset).TimeAgo(referenceTime);

            Assert.Equal(expectedText, actualText);
        }

        [Fact]
        public void HLDateTime_TimeAgoWithoutReference_shouldMeasureFromNow()
        {
            Assert.Equal("5 minut temu", DateTime.Now.AddMinutes(-5).TimeAgo());
        }

        // Timestamps up to 9999999999 are seconds; anything larger is milliseconds.
        [Fact]
        public void HLDateTime_FromUnixTimestamp_atSecondsLimit_shouldTreatAsSeconds()
        {
            Assert.Equal(new DateTime(2286, 11, 20, 17, 46, 39), HLDateTime.FromUnixTimestamp(9999999999L));
        }

        [Fact]
        public void HLDateTime_FromUnixTimestamp_aboveSecondsLimit_shouldTreatAsMilliseconds()
        {
            Assert.Equal(new DateTime(1970, 4, 26, 17, 46, 40), HLDateTime.FromUnixTimestamp(10000000000L));
        }
    }
}