namespace ComparisonOrchestrator.Models.Output
{
    public class ResultModel
    {
        public string FileName { get; set; }
        public bool FileExists { get; set; }
        public bool ShouldUpload { get; set; } 
        public string Reason { get; set; }
    }
}