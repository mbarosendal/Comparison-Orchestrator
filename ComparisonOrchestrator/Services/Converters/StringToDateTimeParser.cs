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
        public static DateTime? Parse(string value, bool isSource)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            if (DateTime.TryParseExact(value, InvariantFormats, Invariant,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out var dt))
                return ChangeIfSourceIsMidnight(dt);

            // Prioritize Danish formats over US formats? This means 02/03/2026 will be 2nd of March, 2026 (DA), not 3rd of February, 2026 (US) - otherwise switch this and the next condition to change priority
            if (DateTime.TryParseExact(value, DanishFormats, Da,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out dt))
                return ChangeIfSourceIsMidnight(dt);

            if (DateTime.TryParseExact(value, UsFormats, Us,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out dt))
                return ChangeIfSourceIsMidnight(dt);

            if (DateTime.TryParse(value, Da,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out dt))
                return ChangeIfSourceIsMidnight(dt);

            if (DateTime.TryParse(value, Us,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out dt))
                return ChangeIfSourceIsMidnight(dt);

            if (DateTime.TryParse(value, Invariant,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out dt))
                return ChangeIfSourceIsMidnight(dt);

            return null;
        }

        private static DateTime ChangeIfSourceIsMidnight(DateTime dt)
        {
            // If time is EXACTLY 00:00:00 - change ToD to 23:59 same day
            if (dt.TimeOfDay == TimeSpan.Zero)
            {
                return new DateTime(
                    dt.Year, dt.Month, dt.Day,
                    23, 59, 0,
                    dt.Kind
                );
            }

            return dt;
        }
    }
}