using System;
using System.Globalization;

namespace ComparisonOrchestrator.Services.Converters
{
    public static class StringToDateParser
    {
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
        private static readonly CultureInfo Da = new CultureInfo("da-DK");
        private static readonly CultureInfo Us = new CultureInfo("en-US");

        public static readonly string[] InvariantFormats = {
            "yyyy-MM-dd",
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

        public static readonly string[] DanishFormats = {
            "d. MMM yyyy HH:mm",
            "d. MMM yyyy, HH:mm",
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

        public static readonly string[] UsFormats = {
            "M/d/yyyy h:mm:ss tt",
            "M/d/yyyy h:mm tt",
            "MM/dd/yyyy h:mm:ss tt",
            "MM/dd/yyyy h:mm tt",
        };

        // Tries to parse a datetime string using multiple formats and cultures, returns null only if all attempts fail
        public static DateTime? Parse(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            if (DateTime.TryParseExact(value, InvariantFormats, Invariant,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out var dt))
                return dt;

            if (DateTime.TryParseExact(value, DanishFormats, Da,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out dt))
                return dt;

            if (DateTime.TryParseExact(value, UsFormats, Us,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out dt))
                return dt;

            if (DateTime.TryParse(value, Da,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out dt))
                return dt;

            if (DateTime.TryParse(value, Us,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out dt))
                return dt;

            if (DateTime.TryParse(value, Invariant,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                out dt))
                return dt;

            return null;
        }
    }
}