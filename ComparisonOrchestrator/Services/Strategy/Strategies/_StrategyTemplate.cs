using ComparisonOrchestrator.Models.Input;
using ComparisonOrchestrator.Models.Output;
using System;
using System.Collections.Generic;

namespace ComparisonOrchestrator.Services.Strategy.Strategies
{
    public class _StrategyTemplate : IComparisonStrategy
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
                        Reason = "File missing in destination"
                    });
                    continue; // always 'continue' to next file pair after handling a case, as we have determined the result for this pair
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