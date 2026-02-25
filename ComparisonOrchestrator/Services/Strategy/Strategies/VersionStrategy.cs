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
                VersionType srcType = StringToVersionParser.DetectType(srcRaw);
                VersionType dstType = StringToVersionParser.DetectType(dstRaw);

                // Case 3: Check if the detected types are different from each other or unsupported
                if (srcType != dstType ||
                    srcType == VersionType.Unknown)
                {
                    results.Add(new ResultModel
                    {
                        FileName = pair.FileName,
                        FileExists = true,
                        ShouldUpload = true, // Upload to be safe??
                        Reason = $"Version types differ or unsupported ({srcType.ToString()} & {dstType.ToString()})"
                    });
                    continue;
                }

                // Try to parse the version values based on their detected type
                var srcVal = StringToVersionParser.ParseValue(srcRaw, srcType);
                var dstVal = StringToVersionParser.ParseValue(dstRaw, dstType);

                // Add null check in cae ParseValue() fails to parse the value for some reason?

                // Try to compare the version values with CompareTo() which returns int = >0 for source newer, <0 for destination newer, 0 for equal
                int cmp = StringToVersionParser.Compare(srcVal, dstVal, srcType);
                bool isSourceNewer = cmp > 0; 

                results.Add(new ResultModel
                {
                    FileName = pair.FileName,
                    FileExists = true,
                    ShouldUpload = isSourceNewer,
                    Reason = isSourceNewer
                        ? "Source version is newer"
                        : (cmp == 0 ? "Versions are equal" : "Destination version is newer")
                });
            }

            return results;
        }
    }
}