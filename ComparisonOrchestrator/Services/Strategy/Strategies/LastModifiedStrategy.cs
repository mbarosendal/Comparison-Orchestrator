using ComparisonOrchestrator.Models.Input;
using ComparisonOrchestrator.Models.Output;
using System;
using System.Collections.Generic;

namespace ComparisonOrchestrator.Services.Strategy.Strategies
{
    public class LastModifiedStrategy : IComparisonStrategy
    {
        public List<ResultModel> Compare(List<FilePair> files)
        {
            var results = new List<ResultModel>();

            foreach (var pair in files)
            {
                // Case 1: Destination missing
                if (pair.Destination == null)
                {
                    results.Add(new ResultModel
                    {
                        FileName = pair.FileName,
                        FileExists = false,
                        ShouldUpload = true,
                        Reason = "File missing in destination"
                    });
                    continue;
                }

                // Try to parse raw values as datetime
                var srcDate = ParseDate(pair.Source.Value);
                var dstDate = ParseDate(pair.Destination.Value);

                // Case 2: Missing timestamps
                if (!srcDate.HasValue || !dstDate.HasValue)
                {
                    results.Add(new ResultModel
                    {
                        FileName = pair.FileName,
                        FileExists = true,
                        ShouldUpload = true, // conservative decision
                        Reason = "Missing or invalid timestamp"
                    });
                    continue;
                }

                // Case 3: Compare timestamps
                bool shouldUpload = srcDate.Value > dstDate.Value;

                results.Add(new ResultModel
                {
                    FileName = pair.FileName,
                    FileExists = true,
                    ShouldUpload = shouldUpload,
                    Reason = shouldUpload
                        ? "Source timestamp is newer"
                        : "Destination is up to date"
                });
            }

            return results;
        }

        // Different formats we can try to map the raw datetime to
        private static readonly string[] SupportedFormats = new[]
        {
            "yyyy-MM-dd", // Dalux API format (no time of day supplied)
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
            "MM/dd/yyyy HH:mm", // The defalt PAD-format in data tables
            "MM/dd/yyyy",
        };

        private DateTime? ParseDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            if (DateTime.TryParse(value,
                                  System.Globalization.CultureInfo.InvariantCulture,
                                  System.Globalization.DateTimeStyles.AllowWhiteSpaces,
                                  out var dt))
                return dt;

            if (DateTime.TryParseExact(value,
                                       SupportedFormats,
                                       System.Globalization.CultureInfo.InvariantCulture,
                                       System.Globalization.DateTimeStyles.AllowWhiteSpaces,
                                       out dt))
                return dt;

            return null;
        }
    }
}