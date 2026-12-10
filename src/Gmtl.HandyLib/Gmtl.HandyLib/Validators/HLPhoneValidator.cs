namespace Gmtl.HandyLib.Validators
{
    /// <summary>
    /// Phone numbers validator
    /// </summary>
    public static class HLPhoneValidator
    {
        private const int MinDigits = 9;

        // E.164: an international number has at most 15 digits, country code included.
        private const int MaxDigits = 15;

        /// <summary>
        /// Test if provided string is valid phone number
        /// </summary>
        /// <remarks>
        /// Spaces, dashes, parentheses and '+' are ignored. The number must have 9 to 15 digits (E.164 maximum);
        /// a leading "00" international prefix stands in for '+' and does not count toward the limit.
        /// </remarks>
        /// <param name="input"></param>
        /// <returns></returns>
        public static bool IsValidPhoneNumber(this string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            try
            {
                input = input.Replace(" ", string.Empty).Replace("-", string.Empty).Replace("+", string.Empty).Replace("(", string.Empty).Replace(")", string.Empty);
                foreach (var c in input.ToCharArray())
                    // ASCII 0-9 only: char.IsDigit also accepts other scripts' digits (e.g. Arabic-Indic, fullwidth).
                    if (c < '0' || c > '9')
                        return false;

                if (input.StartsWith("00", System.StringComparison.Ordinal))
                    input = input.Substring(2);

                return input.Length >= MinDigits && input.Length <= MaxDigits;
            }
            catch
            {
                return false;
            }
        }
    }
}
