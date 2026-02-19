namespace Modules.FileComparison.Result
{
    public class Result
    {
        public string FileName { get; set; }
        public bool FileExists { get; set; }
        public bool ShouldUpload { get; set; }
        public string Reason { get; set; }
    }
}