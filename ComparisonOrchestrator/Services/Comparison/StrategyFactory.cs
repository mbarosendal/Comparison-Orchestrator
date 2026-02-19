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

    public interface IComparisonStrategy
    {
        List<Result> Compare(List<FilePair> files);
    }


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




    
