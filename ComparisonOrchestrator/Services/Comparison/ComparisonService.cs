using Modules.FileComparison.Request;
using Modules.FileComparison.Result;
using Modules.FileComparison.Strategy;
using System.Collections.Generic;

namespace Modules.FileComparison.Engine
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