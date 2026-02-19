using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Modules.FileComparison.Request
{
    public class CompareRequest
    {
        public string ComparisonMode { get; set; }
        public List<FilePair> Files { get; set; }
    }

    public class FilePair
    {
        public string FileName { get; set; }
        public FileMetadata Source { get; set; }
        public FileMetadata Destination { get; set; }
    }

    public class FileMetadata
    {
        public string FileName { get; set; }

        // ---- Single-value pathway ----
        /// Raw value provided by PAD for the current comparison mode (string form).
        public string Value { get; set; }


        // ---- Multi-value pathway (for future expansion) ----
        // Strongly-typed, optional fields ----
        public string ContentHash { get; set; }    
        public DateTime? LastModified { get; set; }          
        public int? Version { get; set; }  
    }
}

