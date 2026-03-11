using ComparisonOrchestrator.Models.Input;
using ComparisonOrchestrator.Models.Output;
using ComparisonOrchestrator.Services.Converters;
using System.Collections.Generic;

namespace ComparisonOrchestrator.Services.Strategy.Strategies
{
    public class DateTimeStrategy : IComparisonStrategy
    {
        public List<ResultModel> Compare(List<FilePair> files)
        {
            var results = new List<ResultModel>();

            foreach (var pair in files)
            {
                // Case 1: Destination file is missing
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

                // Try to parse raw timestamps as datetime
                var srcDate = StringToDateTimeParser.Parse(pair.Source.Value, isSource:true);
                var dstDate = StringToDateTimeParser.Parse(pair.Destination.Value, isSource:false);

                // Case 2: Invalid or missing timestamps
                if (!srcDate.HasValue || !dstDate.HasValue)
                {
                    results.Add(new ResultModel
                    {
                        FileName = pair.FileName,
                        FileExists = true,
                        ShouldUpload = true,
                        Reason = "Missing or invalid timestamp"
                    });
                    continue;
                }

                // Case 3: Compare timestamps to determine if upload is needed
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
    }
}