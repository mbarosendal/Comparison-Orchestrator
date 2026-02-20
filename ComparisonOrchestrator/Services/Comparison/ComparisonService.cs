using ComparisonOrchestrator.Models.Input;
using ComparisonOrchestrator.Models.Output;
using ComparisonOrchestrator.Services.Strategy;
using System.Collections.Generic;

namespace ComparisonOrchestrator.Services.Comparison
{
    public class ComparisonService
    {
        private readonly IComparisonStrategy _strategy;

        public ComparisonService(IComparisonStrategy strategy)
        {
            _strategy = strategy;
        }

        public List<ResultModel> Compare(List<FilePair> files)
        {
            return _strategy.Compare(files);
        }
    }
}