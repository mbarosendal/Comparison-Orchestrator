using ComparisonOrchestrator.Services.Comparison;

namespace LocalTestHarness
{
    internal class ComparisonService
    {
        private IComparisonStrategy strategy;

        public ComparisonService(IComparisonStrategy strategy)
        {
            this.strategy = strategy;
        }
    }
}