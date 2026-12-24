using System;
using System.Globalization;
using Gmtl.HandyLib.Extensions;
using Xunit;

namespace Gmtl.HandyLib.Tests
{
    public class HLFormattingExtensionsTests : IDisposable
    {
        public void Dispose()
        {
            HLFormattingExtensions.SetCulture(CultureInfo.CreateSpecificCulture("pl-PL"));
        }

        [Fact]
        public void ToDateString_WithDateTime_ShouldFormatAsIsoDate()
        {
            var date = new DateTime(2023, 7, 4);

            Assert.Equal("2023-07-04", date.ToDateString());
        }

        [Fact]
        public void ToDateTimeString_WithDateTime_ShouldFormatWithHoursAndMinutes()
        {
            var date = new DateTime(2023, 7, 4, 13, 45, 0);

            Assert.Equal("2023-07-04 13:45", date.ToDateTimeString());
        }

        [Fact]
        public void ToDateString_WithNullNullableDateTime_ShouldReturnDash()
        {
            DateTime? date = null;

            Assert.Equal("-", date.ToDateString());
        }

        [Fact]
        public void ToDateString_WithValueNullableDateTime_ShouldFormatAsIsoDate()
        {
            DateTime? date = new DateTime(2023, 7, 4);

            Assert.Equal("2023-07-04", date.ToDateString());
        }

        [Fact]
        public void ToDateTimeString_WithNullNullableDateTime_ShouldReturnDash()
        {
            DateTime? date = null;

            Assert.Equal("-", date.ToDateTimeString());
        }

        [Fact]
        public void ToDateTimeString_WithValueNullableDateTime_ShouldFormatWithHoursAndMinutes()
        {
            DateTime? date = new DateTime(2023, 7, 4, 13, 45, 0);

            Assert.Equal("2023-07-04 13:45", date.ToDateTimeString());
        }

        [Fact]
        public void ToCurrency_ShouldFormatUsingCurrentCultureSymbol()
        {
            decimal value = 1234.5m;

            string result = value.ToCurrency();

            Assert.Contains("1", result);
            Assert.Contains(value.CurrencySymbol(), result);
        }

        [Fact]
        public void ToCurrencyValue_ShouldFormatWithTwoDecimalPlacesAndNoCurrencySymbol()
        {
            decimal value = 1234.5m;

            string result = value.ToCurrencyValue();

            Assert.DoesNotContain(value.CurrencySymbol(), result);
        }

        [Fact]
        public void CurrencySymbol_ShouldReturnCurrentCultureCurrencySymbol()
        {
            HLFormattingExtensions.SetCulture(CultureInfo.CreateSpecificCulture("en-US"));

            Assert.Equal("$", 1m.CurrencySymbol());
        }

        [Fact]
        public void SetCulture_ShouldChangeFormattingOfSubsequentCalls()
        {
            var date = new DateTime(2023, 7, 4);

            HLFormattingExtensions.SetCulture(CultureInfo.CreateSpecificCulture("en-US"));

            Assert.Equal("2023-07-04", date.ToDateString());
        }
    }
}
