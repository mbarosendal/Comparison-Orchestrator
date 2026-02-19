using ComparisonOrchestrator.Services.Comparison;
using Modules.FileComparison.Request;
using Modules.FileComparison.Result;
using System.Collections.Generic;

namespace ComparisonOrchestrator.Services.Comparison.Strategies
{
    // Possible default strategy if we have can universally say what comparison to do ...
    //public class DefaultStrategy : IComparisonStrategy
    //{
    //    public List<Result> Compare(List<FilePair> files)
    //    {
    //        var results = new List<Result>();

    //        foreach (var pair in files)
    //        {
    //            results.Add(new Result
    //            {
    //                FileName = pair.FileName,
    //                FileExists = pair.Destination != null,
    //                ShouldUpload = pair.Destination == null,
    //                Reason = pair.Destination == null
    //                    ? "File missing in destination"
    //                    : "No comparison mode: assuming existing file is OK"
    //            });
    //        }

    //        return results;
    //    }
    //}
}