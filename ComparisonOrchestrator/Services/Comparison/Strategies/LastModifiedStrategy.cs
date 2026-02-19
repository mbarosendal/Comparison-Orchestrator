using ComparisonOrchestrator.Services.Comparison;
using Modules.FileComparison.Request;
using Modules.FileComparison.Result;
using System;
using System.Collections.Generic;

namespace ComparisonOrchestrator.Services.Comparison.Strategies
{
    public class LastModifiedStrategy : IComparisonStrategy
    {
        public List<Result> Compare(List<FilePair> files)
        {
            var results = new List<Result>();

            foreach (var pair in files)
            {
                // Handle destination file missing
                if (pair.Destination == null)
                {
                    results.Add(new Result
                    {
                        FileName = pair.FileName,
                        FileExists = false,
                        ShouldUpload = true,
                        Reason = "File missing in destination"
                    });
                    continue;
                }

                // Parse dates
                DateTime srcDate = pair.Source.LastModified ?? DateTime.MinValue;
                DateTime dstDate = pair.Destination.LastModified ?? DateTime.MinValue;

                bool shouldUpload = srcDate > dstDate;

                results.Add(new Result
                {
                    FileName = pair.FileName,
                    FileExists = true,
                    ShouldUpload = shouldUpload,
                    Reason = shouldUpload ? "Newer file in source" : "Destination is up to date"
                });
            }

            return results;
        }
    }
}