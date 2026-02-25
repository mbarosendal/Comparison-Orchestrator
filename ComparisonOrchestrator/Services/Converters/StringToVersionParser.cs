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
            if (string.IsNullOrWhiteSpace(raw))
                return VersionType.Unknown;

            raw = raw.Trim();

            if (raw.Length == 1 && char.IsLetter(raw[0]))
                return VersionType.Letter;

            if (Version.TryParse(raw, out _))
                return VersionType.DottedVersion;

            if (long.TryParse(raw, NumberStyles.Integer, Inv, out _) ||
                long.TryParse(raw, NumberStyles.Integer, Da, out _))
                return VersionType.Integer;

            if (decimal.TryParse(raw, NumberStyles.Number, Inv, out _) ||
                decimal.TryParse(raw, NumberStyles.Number, Da, out _))
                return VersionType.Decimal;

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