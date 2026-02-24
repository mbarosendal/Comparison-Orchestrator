using ComparisonOrchestrator.Models.Input;
using ComparisonOrchestrator.Models.Output;
using System;
using System.Collections.Generic;

namespace ComparisonOrchestrator.Services.Strategy.Strategies
{
    public class ContentHashStrategy : IComparisonStrategy
    {
        public List<ResultModel> Compare(List<FilePair> files)
        {
            var results = new List<ResultModel>();

            foreach (var pair in files)
            {
                // First check: Handle destination file missing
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

                // Second check: Handle content hashes missing
                if (string.IsNullOrWhiteSpace(pair.Source.Value) || string.IsNullOrWhiteSpace(pair.Destination.Value))
                {
                    results.Add(new ResultModel
                    {
                        FileName = pair.FileName,
                        FileExists = true,
                        ShouldUpload = true,
                        Reason = "One or both content hashes missing"
                    });
                    continue;
                }

                // Third check: Compare content hashes
                bool match = pair.Source.Value.Trim().Equals(pair.Destination.Value.Trim(), StringComparison.OrdinalIgnoreCase);

                results.Add(new ResultModel
                {
                    FileName = pair.FileName,
                    FileExists = true,
                    ShouldUpload = !match, // (different = UPLOAD, same = DON'T upload)
                    Reason = match ? "Content hash matches" : "Content hash differs"
                });
            }

            return results;
        }
    }
}