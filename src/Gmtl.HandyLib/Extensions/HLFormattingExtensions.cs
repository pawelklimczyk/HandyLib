// -------------------------------------------------------------------------------------------------------------------
// <copyright company="Gemotial" file="HLFormattingHelpers.cs" project="Gmtl.HandyLib" date="2020-11-04 11:03">
// 
// </copyright>
// -------------------------------------------------------------------------------------------------------------------

using System;
using System.Globalization;
using System.Text;

namespace Gmtl.HandyLib.Extensions
{
    public static class HLFormattingExtensions
    {
        private static CultureInfo culture = CultureInfo.CreateSpecificCulture("pl-PL");

        public static void SetCulture(CultureInfo newCulture)
        {
            culture = newCulture;
        }

        public static string ToDateString(this DateTime date)
        {
            return date.ToString("yyyy-MM-dd", culture);
        }

        public static string ToDateTimeString(this DateTime date)
        {
            return date.ToString("yyyy-MM-dd HH:mm", culture);
        }

        public static string ToDateString(this DateTime? date)
        {
            if (date.HasValue)
            {
                return date.Value.ToString("yyyy-MM-dd", culture);
            }

            return "-";
        }

        public static string ToDateTimeString(this DateTime? date)
        {
            if (date.HasValue)
            {
                return date.Value.ToString("yyyy-MM-dd HH:mm", culture);
            }

            return "-";
        }

        /// <summary>
        /// Short duration text such as "1d 2h 3m 4s". Zero days, hours and minutes are skipped; seconds are always shown.
        /// </summary>
        public static string ToCustomString(this TimeSpan timeSpan)
        {
            var sb = new StringBuilder();

            if (timeSpan.Days != 0)
                sb.Append($"{timeSpan.Days}d ");

            if (timeSpan.Hours != 0)
                sb.Append($"{timeSpan.Hours}h ");

            if (timeSpan.Minutes != 0)
                sb.Append($"{timeSpan.Minutes}m ");

            sb.Append($"{timeSpan.Seconds}s");

            return sb.ToString();
        }

        public static string ToCurrency(this decimal value)
        {
            return value.ToString("C2", culture);
        }

        public static string ToCurrencyValue(this decimal value)
        {
            return value.ToString("N2", culture);
        }

        public static string CurrencySymbol(this decimal value)
        {
            return culture.NumberFormat.CurrencySymbol;
        }
    }
}