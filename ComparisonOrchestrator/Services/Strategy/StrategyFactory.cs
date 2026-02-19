using ComparisonOrchestrator.Services.Comparison.Strategies;
using Modules.FileComparison.Request;
using Modules.FileComparison.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComparisonOrchestrator.Services.Comparison
{

    // Contract for all comparison strategies - each strategy will implement this interface to provide its own comparison logic based on the input file pairs and return a list of results indicating which files should be uploaded and why
    public interface IComparisonStrategy
    {
        List<ResultModel> Compare(List<FilePair> files);
    }


    // Strategy pattern to allow for different comparison modes to be implemented and selected at runtime based on input parameters
    public static class StrategyFactory
    {
        public static IComparisonStrategy Create(string mode)
        {
            if (string.IsNullOrWhiteSpace(mode))
                return new DefaultStrategy();

            switch (mode.Trim().ToLowerInvariant())
            {
                case "contenthash":
                    return new ContentHashStrategy();

                case "lastmodified":
                    return new LastModifiedStrategy();

                default:
                    return new DefaultStrategy();
            }
        }
    }
}




    
