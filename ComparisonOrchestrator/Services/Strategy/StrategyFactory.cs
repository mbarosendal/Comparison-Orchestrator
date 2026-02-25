using ComparisonOrchestrator.Models.Input;
using ComparisonOrchestrator.Models.Output;
using ComparisonOrchestrator.Services.Strategy.Strategies;
using System.Collections.Generic;

namespace ComparisonOrchestrator.Services.Strategy
{

    // Interface for all comparison strategies - each strategy must implement this contract
    public interface IComparisonStrategy
    {
        List<ResultModel> Compare(List<FilePair> files);
    }


    // Factory to produce the relevant strategy object based on the provided comparison strategy
    public static class StrategyFactory
    {
        public static IComparisonStrategy Create(string strategy)
        {
            if (string.IsNullOrWhiteSpace(strategy))
                return new DefaultStrategy();

            switch (strategy.Trim().ToLowerInvariant())
            {
                case "contenthash":
                    return new ContentHashStrategy();
                case "lastmodified":
                    return new LastModifiedStrategy();
                case "version":                        
                    return new VersionStrategy();
                default:
                    return new DefaultStrategy();
            }
        }
    }
}





