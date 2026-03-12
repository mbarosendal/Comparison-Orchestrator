using System;
using System.Globalization;

namespace ComparisonOrchestrator.Services.Converters
{
    public static class StringToDateTimeParser
    {
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
        private static readonly CultureInfo Da = new CultureInfo("da-DK");
        private static readonly CultureInfo Us = new CultureInfo("en-US");

        public static readonly string[] InvariantFormats = {
            "yyyy-MM-dd", // Dalux API format
            "yyyy-MM-ddTHH:mm:ss",
            "yyyy-MM-dd HH:mm:ss",
            "yyyy-MM-ddTHH:mm:ssZ",
            "yyyy-MM-ddTHH:mm:ss.fffZ",

            "dd.MM.yyyy HH:mm",
            "dd.MM.yyyy, HH:mm",
            "dd.MM.yyyy",

            "dd/MM/yyyy HH:mm",
            "dd/MM/yyyy",

            "dd-MM-yyyy HH:mm",
            "dd-MM-yyyy",

            "MM/dd/yyyy HH:mm",
            "MM/dd/yyyy"
        };

        // Standard Danish format is DD.MM.YYYY
        public static readonly string[] DanishFormats = {
            "d. MMM yyyy HH:mm",
            "d. MMM yyyy, HH:mm", // Dalux UI format (e.g "20. feb 2026, 17:24")
            "dd. MMM yyyy HH:mm",
            "dd. MMM yyyy, HH:mm",

            "d. MMMM yyyy HH:mm",
            "d. MMMM yyyy, HH:mm",
            "dd. MMMM yyyy HH:mm",
            "dd. MMMM yyyy, HH:mm",

            "d. MMM yyyy HH:mm:ss",
            "d. MMM yyyy, HH:mm:ss",
            "d. MMMM yyyy HH:mm:ss",
            "d. MMMM yyyy, HH:mm:ss",

            "d-M-yyyy HH:mm",
            "dd-MM-yyyy HH:mm",
            "d/M/yyyy HH:mm",
            "dd/MM/yyyy HH:mm",
            "d.M.yyyy HH:mm",
            "dd.MM.yyyy HH:mm",

            "d-M-yyyy",
            "dd-MM-yyyy",
            "d/M/yyyy",
            "dd/MM/yyyy",
            "d.M.yyyy",
            "dd.MM.yyyy"
        };

        // Standard US format is MM/DD/YYYY
        public static readonly string[] UsFormats = {
            "M/d/yyyy h:mm:ss tt", // Power Automate data table format
            "M/d/yyyy h:mm tt",
            "MM/dd/yyyy h:mm:ss tt",
            "MM/dd/yyyy h:mm tt",
        };

        // Tries to parse a datetime string using multiple formats and cultures, prioritize exact parsing first, and return null only if all attempts fail
        // Could add parsing explanation in Reason column for which format was used??
        public static DateTime? Parse(string value, bool isSource, out string result)
        {
            result = null;

            if (string.IsNullOrWhiteSpace(value))
                return null;

            // Try invariant formats first
            if (DateTime.TryParseExact(value, InvariantFormats, Invariant,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out var dt))
                return FinalizeResult(dt, isSource, out result);

            // Then Danish formats
            if (DateTime.TryParseExact(value, DanishFormats, Da,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out dt))
                return FinalizeResult(dt, isSource, out result);

            // Then US formats
            if (DateTime.TryParseExact(value, UsFormats, Us,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out dt))
                return FinalizeResult(dt, isSource, out result);

            // Fallback Danish
            if (DateTime.TryParse(value, Da,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out dt))
                return FinalizeResult(dt, isSource, out result);

            // Fallback US
            if (DateTime.TryParse(value, Us,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out dt))
                return FinalizeResult(dt, isSource, out result);

            // Fallback invariant
            if (DateTime.TryParse(value, Invariant,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out dt))
                return FinalizeResult(dt, isSource, out result);

            result = null;
            return null;
        }

        private static DateTime FinalizeResult(DateTime dt, bool isSource, out string result)
        {
            if (isSource && dt.TimeOfDay == TimeSpan.Zero)
            {
                result = " (midnight changed)";
                return new DateTime(dt.Year, dt.Month, dt.Day, 23, 59, 0, dt.Kind);
            }

            result = null;
            return dt;
        }
    }
}