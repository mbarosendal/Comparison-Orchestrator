using ComparisonOrchestrator.Models.Input;
using ComparisonOrchestrator.Models.Output;
using ComparisonOrchestrator.Services.Converters;
using System.Collections.Generic;

namespace ComparisonOrchestrator.Services.Strategy.Strategies
{
    public class VersionStrategy : IComparisonStrategy
    {
        public List<ResultModel> Compare(List<FilePair> files)
        {
            var results = new List<ResultModel>();

            foreach (var pair in files)
            {
                // Case 1: Handle destination file missing
                if (pair.Destination == null)
                {
                    results.Add(new ResultModel
                    {
                        FileName = pair.FileName,
                        FileExists = false,
                        ShouldUpload = true,
                        Reason = "Destination missing"
                    });
                    continue;
                }

                var srcRaw = pair.Source.Value?.Trim();
                var dstRaw = pair.Destination.Value?.Trim();

                // Case 2: Handle missing or invalid version values
                if (string.IsNullOrWhiteSpace(srcRaw) || string.IsNullOrWhiteSpace(dstRaw))
                {
                    results.Add(new ResultModel
                    {
                        FileName = pair.FileName,
                        FileExists = true,
                        ShouldUpload = true,
                        Reason = "Missing or invalid version value"
                    });
                    continue;
                }

                // Detect the type of version (integer, decimal, letter, dotted) for both source and destination
                var srcKind = StringToVersionParser.DetectType(srcRaw);
                var dstKind = StringToVersionParser.DetectType(dstRaw);

                // If version types are different we cannot compare, so upload to be safe
                if (srcKind != dstKind ||
                    srcKind == VersionType.Unknown)
                {
                    results.Add(new ResultModel
                    {
                        FileName = pair.FileName,
                        FileExists = true,
                        ShouldUpload = true,
                        Reason = "Version types differ or unsupported"
                    });
                    continue;
                }

                var srcVal = StringToVersionParser.ParseValue(srcRaw, srcKind);
                var dstVal = StringToVersionParser.ParseValue(dstRaw, dstKind);

                int cmp = StringToVersionParser.Compare(srcVal, dstVal, srcKind);
                bool shouldUpload = cmp > 0;

                results.Add(new ResultModel
                {
                    FileName = pair.FileName,
                    FileExists = true,
                    ShouldUpload = shouldUpload,
                    Reason = shouldUpload
                        ? "Source version is newer"
                        : (cmp == 0 ? "Versions are equal" : "Destination is newer")
                });
            }

            return results;
        }
    }
}