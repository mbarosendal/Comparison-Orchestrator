namespace ComparisonOrchestrator.Models.Output
{
    public class ResultModel
    {
        public string FileName { get; set; }
        public bool FileExists { get; set; }
        public bool Result { get; set; } 
        public string Reason { get; set; }
    }
}