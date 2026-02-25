using System;
using System.Globalization;

public enum VersionType
{
    Letter,
    Integer,
    Decimal,
    DottedVersion,
    Unknown
}

namespace ComparisonOrchestrator.Services.Converters
{
    public static class StringToVersionParser
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static readonly CultureInfo Da = new CultureInfo("da-DK");

        public static VersionType DetectType(string raw)
        {
            // Check for null, empty, or whitespace input first to avoid unnecessary processing
            if (string.IsNullOrWhiteSpace(raw))
                return VersionType.Unknown;

            raw = raw.Trim();

            // Check if it's a single letter (e.g., "A", "b"). This is done first to avoid misclassifying single-character versions as integers or decimals
            if (raw.Length == 1 && char.IsLetter(raw[0]))
                return VersionType.Letter;

            // Try to parse as a dotted version (e.g., "1.0.0"). This is done before numeric parsing to avoid misclassifying versions like "1.0" as decimals
            if (Version.TryParse(raw, out _))
                return VersionType.DottedVersion;

            // Try to parse as integer or decimal using both invariant and Danish cultures, since the input might be in either format
            if (long.TryParse(raw, NumberStyles.Integer, Inv, out _) ||
                long.TryParse(raw, NumberStyles.Integer, Da, out _))
                return VersionType.Integer;

            // Try to parse as decimal using both invariant and Danish cultures, since the input might be in either format
            if (decimal.TryParse(raw, NumberStyles.Number, Inv, out _) ||
                decimal.TryParse(raw, NumberStyles.Number, Da, out _))
                return VersionType.Decimal;

            // If none of the above checks succeeded, we classify it as Unknown
            return VersionType.Unknown;
        }

        public static object? ParseValue(string raw, VersionType kind)
        {
            raw = raw.Trim();

            return kind switch
            {
                VersionType.Letter =>
                    raw[0], // char

                VersionType.Integer =>
                    long.TryParse(raw, NumberStyles.Integer, Inv, out var i1)
                        ? i1
                        : long.Parse(raw, Da),

                VersionType.Decimal =>
                    decimal.TryParse(raw, NumberStyles.Number, Inv, out var d1)
                        ? d1
                        : decimal.Parse(raw, NumberStyles.Number, Da),

                VersionType.DottedVersion =>
                    Version.TryParse(raw, out var v) ? v : null,

                _ => null
            };
        }

        public static int Compare(object a, object b, VersionType kind)
        {
            return kind switch
            {
                VersionType.Letter => ((char)a).CompareTo((char)b),
                VersionType.Integer => ((long)a).CompareTo((long)b),
                VersionType.Decimal => ((decimal)a).CompareTo((decimal)b),
                VersionType.DottedVersion => ((Version)a).CompareTo((Version)b),
                _ => StringComparer.OrdinalIgnoreCase.Compare(a.ToString(), b.ToString())
            };
        }
    }
}