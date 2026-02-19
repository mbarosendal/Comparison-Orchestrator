using ComparisonOrchestrator.Services.Comparison;
using Modules.FileComparison.Request;
using Modules.FileComparison.Result;
using System;
using System.Collections.Generic;

namespace ComparisonOrchestrator.Services.Comparison.Strategies
{
    public class ContentHashStrategy : IComparisonStrategy
    {
        public List<ResultModel> Compare(List<FilePair> files)
        {
            var results = new List<ResultModel>();

            foreach (var pair in files)
            {
                // Handle destination file missing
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

                // Compare values
                bool match = pair.Source.Value == pair.Destination.Value;

                results.Add(new ResultModel
                {
                    FileName = pair.FileName,
                    FileExists = true,
                    ShouldUpload = !match,
                    Reason = match ? "Content hash matches" : "Hash differs"
                });
            }

            return results;
        }
    }
}