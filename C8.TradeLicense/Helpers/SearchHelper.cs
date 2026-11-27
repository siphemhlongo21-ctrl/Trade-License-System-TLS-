using System;
using System.Text.RegularExpressions;

namespace C8.TradeLicense.Helpers
{
    public static class SearchHelper
    {
        // trims both ends, collapses inner whitespace (incl. non-breaking spaces); blank => null
        public static string Normalize(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            return Regex.Replace(input.Trim(), @"\s+", " ");
        }
        public static bool ContainsIgnoreCase(this string source, string value)
        {
            return source != null && value != null &&
                   source.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }
        public static bool EqualsIgnoreCase(this string source, string value)
        {
            return source != null && value != null &&
                   string.Equals(source.Trim(), value.Trim(), StringComparison.OrdinalIgnoreCase);
        }
        // letters or blanks => -1 (matches nothing) instead of throwing FormatException
        public static int ToIntOrDefault(string input)
        {
            int n;
            return int.TryParse(input == null ? null : input.Trim(), out n) ? n : -1;
        }
    }
}
