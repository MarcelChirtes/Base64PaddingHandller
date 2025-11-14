using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Base64Tools
{
    public static class Base64Handler
    {
        private const string Base64Alphabet =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";

        private static bool IsValidBase64Alphabet(string input)
        {
            string noPadding = input.TrimEnd('=');
            return noPadding.All(c => Base64Alphabet.Contains(c));
        }

        public static string TrimPadding(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            if (!IsValidBase64Alphabet(input))
                return input;

            return input.TrimEnd('=');
        }

        public static string TryRefill(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            if (!IsValidBase64Alphabet(input))
                return input;

            string noPadding = input.TrimEnd('=');
            int mod = noPadding.Length % 4;

            int paddingNeeded = mod switch
            {
                0 => 0,
                2 => 2,
                3 => 1,
                _ => throw new FormatException("Invalid Base64 length.")
            };

            return noPadding + new string('=', paddingNeeded);
        }
    }

    public static class Base64HandlerSpan
    {
        private const string Alphabet =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";

        public static bool IsValidBase64Alphabet(ReadOnlySpan<char> input)
        {
            ReadOnlySpan<char> noPadding = input.TrimEnd('=');

            for (int i = 0; i < noPadding.Length; i++)
            {
                if (Alphabet.AsSpan().IndexOf(noPadding[i]) < 0)
                    return false;
            }
            return true;
        }

        public static string TrimPadding(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            if (!IsValidBase64Alphabet(input.AsSpan()))
                return input;

            return input.TrimEnd('=');
        }

        public static string TryRefill(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            if (!IsValidBase64Alphabet(input.AsSpan()))
                return input;

            ReadOnlySpan<char> noPad = input.AsSpan().TrimEnd('=');
            int mod = noPad.Length % 4;

            int pad = mod switch
            {
                0 => 0,
                2 => 2,
                3 => 1,
                _ => throw new FormatException("Invalid Base64 length")
            };

            return noPad.ToString() + new string('=', pad);
        }
    }

    public static class Base64RegexValidator
    {
        private static readonly Regex StrictBase64Regex = new(
            "^(?:[A-Za-z0-9+/]{4})*(?:[A-Za-z0-9+/]{2}==|[A-Za-z0-9+/]{3}=)?$",
            RegexOptions.Compiled
        );

        public static bool IsStrictBase64(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            return StrictBase64Regex.IsMatch(input);
        }
    }
}
