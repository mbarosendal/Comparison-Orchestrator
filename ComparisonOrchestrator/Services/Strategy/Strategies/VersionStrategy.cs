using ComparisonOrchestrator.Models.Input;
using ComparisonOrchestrator.Models.Output;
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
                // 1) Destination missing = upload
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

                // 2) Parse integer versions from Value


                if (!TryParseInt(pair.Source?.Value, out var srcVer) ||
                    !TryParseInt(pair.Destination?.Value, out var dstVer))
                    
                {
                    results.Add(new ResultModel
                    {
                        FileName = pair.FileName,
                        FileExists = true,
                        ShouldUpload = true,
                        Reason = "Missing or invalid version"
                    });
                    continue;
                }

                // 3) Compare: upload if source version is higher
                bool shouldUpload = srcVer > dstVer;

                results.Add(new ResultModel
                {
                    FileName = pair.FileName,
                    FileExists = true,
                    ShouldUpload = shouldUpload,
                    Reason = shouldUpload
                                 ? $"Source version {srcVer} > {dstVer}"
                                 : $"Destination is up to date ({dstVer})"
                });
            }

            return results;
        }

        private static bool TryParseInt(string raw, out int value)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                value = default;
                return false;
            }
            return int.TryParse(raw.Trim(), out value);
        }
    }
}