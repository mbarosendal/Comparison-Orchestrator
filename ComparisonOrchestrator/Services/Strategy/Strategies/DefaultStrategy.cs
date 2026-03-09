using ComparisonOrchestrator.Models.Input;
using ComparisonOrchestrator.Models.Output;
using System.Collections.Generic;

namespace ComparisonOrchestrator.Services.Strategy.Strategies
{
    // Possible default strategy/fallback if we can universally say what comparison to do first, second etc ... ??
    public class DefaultStrategy : IComparisonStrategy
    {
        public List<ResultModel> Compare(List<FilePair> files)
        {
            var results = new List<ResultModel>();            

            //foreach (var pair in files)
            //{
            //    results.Add(new ResultModel
            //    {
            //        FileName = pair.FileName,
            //        FileExists = pair.Destination != null,
            //        ShouldUpload = pair.Destination == null,
            //        Reason = pair.Destination == null
            //            ? "File missing in destination"
            //            : "No comparison mode: assuming existing file is OK"
            //    });
            //}

            return results;
        }
    }
}