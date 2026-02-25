using ComparisonOrchestrator.Models.Input;
using ComparisonOrchestrator.Models.Output;
using System;
using System.Collections.Generic;

namespace ComparisonOrchestrator.Services.Strategy.Strategies
{
    // Step 1: Add the new strategy class to the StrategyFactory.cs
    public class _StrategyTemplate : IComparisonStrategy
    {
        public List<ResultModel> Compare(List<FilePair> files)
        {
            var results = new List<ResultModel>();

            foreach (var pair in files)
            {
                // Step 2: Add cases in logical order from broad to specific in order that handles the comparison
                // Case 1: Handle missing destination file
                if (pair.Destination == null)
                {
                    results.Add(new ResultModel
                    {
                        FileName = pair.FileName,
                        FileExists = false,
                        ShouldUpload = true,
                        Reason = "File missing in destination"
                    });
                    continue; // always 'continue' to next file pair after handling a case, as we have determined the result for this pair
                }

                // Case 2: Handle content hashes missing
                if (string.IsNullOrWhiteSpace(pair.Source.Value) || string.IsNullOrWhiteSpace(pair.Destination.Value))
                {
                    results.Add(new ResultModel
                    {
                        FileName = pair.FileName,
                        FileExists = true,
                        ShouldUpload = true,
                        Reason = "One or both <values> missing"
                    });
                    continue;
                }

                // Case 2: Define any additional comparison logic as needed (e.g., compare file sizes, timestamps, etc.) and the resulting ShouldUpload and Reason values to the results-list based on that logic.
                //if (...)
                //{
                // ...
                //}

                // Case 3: 
                // ...

            }

            return results;
        }
    }
}