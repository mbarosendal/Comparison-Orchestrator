namespace ComparisonOrchestrator.Models.Output
{
    public class ResultModel
    {
        public string FileName { get; set; }
        public bool FileExists { get; set; }
        public bool ShouldUpload { get; set; } // Rename to generic column name ("Result"??) to avoid confusion with specific strategies, but it should still indicate whether an action is needed (e.g., upload, update, review) based on the comparison result??
        public string Reason { get; set; }
    }
}