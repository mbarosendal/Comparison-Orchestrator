using System;
using System.Globalization;

public enum VersionType
{
    Letter, // e.g., "A", "b"
    Integer, // e.g., "1", "42"
    Decimal, // e.g. , "1.0", "2,5" (both period and comma should be supported)
    DottedVersion, // e.g. "1.0.0", "2.5.1"
    Unknown
}

namespace ComparisonOrchestrator.Services.Converters
{
    public static class StringToVersionParser
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static readonly CultureInfo Da = new CultureInfo("da-DK");

        // Step 1: Detect the type of version string (Letter, Integer, Decimal, DottedVersion, or Unknown)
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
            if (int.TryParse(raw, NumberStyles.Integer, Inv, out _) ||
                int.TryParse(raw, NumberStyles.Integer, Da, out _))
                return VersionType.Integer;

            // Try to parse as decimal using both invariant and Danish cultures, since the input might be in either format
            if (decimal.TryParse(raw, NumberStyles.Number, Inv, out _) ||
                decimal.TryParse(raw, NumberStyles.Number, Da, out _))
                return VersionType.Decimal;

            // If none of the above checks succeeded, we classify it as Unknown
            return VersionType.Unknown;
        }

        // Step 2: Parse the version string into its appropriate type based on the detected VersionType
        public static object? ParseValue(string raw, VersionType kind)
        {
            raw = raw.Trim();

            return kind switch
            {
                VersionType.Letter =>
                   char.ToLower(raw[0]), // Already confirmed to be a single letter in DetectType, so we don't need to parse, but we convert to lowercase for case-insensitive comparison, so version "A" and "a" are treated as equal

                VersionType.Integer =>
                    int.TryParse(raw, NumberStyles.Integer, Inv, out var parsedInt)
                        ? parsedInt
                        : int.Parse(raw, Da),

                VersionType.Decimal =>
                    decimal.TryParse(raw, NumberStyles.Number, Inv, out var parsedDecimal)
                        ? parsedDecimal
                        : decimal.Parse(raw, NumberStyles.Number, Da),

                VersionType.DottedVersion =>
                    Version.TryParse(raw, out var parsedVersion) ? parsedVersion : null,

                _ => null
            };
        }

        // Step 3: Compare two parsed version values based on their VersionType - assuming that the inputs are already parsed into their correct types
        public static int Compare(object a, object b, VersionType kind)
        {
            return kind switch
            {
                VersionType.Letter => ((char)a).CompareTo((char)b),
                VersionType.Integer => ((int)a).CompareTo((int)b),
                VersionType.Decimal => ((decimal)a).CompareTo((decimal)b),
                VersionType.DottedVersion => ((Version)a).CompareTo((Version)b),
                _ => StringComparer.OrdinalIgnoreCase.Compare(a.ToString(), b.ToString())
            };
        }
    }
}