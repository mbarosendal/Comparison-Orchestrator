using ComparisonOrchestrator.Models.Input;
using System;
using System.Collections.Generic;
using System.Data;

namespace ComparisonOrchestrator.Services.Converters
{
    public static class DataTableToObjectMapper
    {
        public static CompareRequest BuildRequest(DataTable tblSource, DataTable tblDestination, string strategyName)
        {
            var request = new CompareRequest
            {
                Strategy = strategyName,
                Files = new List<FilePair>()
            };

            // Look through both tables to create the file pairs
            foreach (DataRow srcRow in tblSource.Rows)
            {
                string srcFileName = srcRow["FileName"]?.ToString();
                string srcValue = srcRow["Value"]?.ToString();

                // Scrub rows with empty or null file names (avoid custom object error for empty rows in PAD)
                 if (string.IsNullOrWhiteSpace(srcFileName))
                    continue;

                // Look for the same file by name in the destination table
                DataRow destRow = FindByName(tblDestination, srcFileName);
                string destValue = destRow?["Value"]?.ToString();

                // Build a list of file pairs by name
                var filePair = new FilePair
                {
                    FileName = srcFileName,
                    Source = new FileMetadata
                    {
                        FileName = srcFileName,
                        Value = srcValue
                    },
                    // Null cases are handled by strategies later
                    Destination = destRow == null ? null : new FileMetadata
                    {
                        FileName = srcFileName,
                        Value = destValue
                    }
                };

                request.Files.Add(filePair);
            }

            return request;
        }

        private static DataRow FindByName(DataTable tblDestination, string srcFileName)
        {
            foreach (DataRow row in tblDestination.Rows)
                if (row["FileName"].ToString().Equals(srcFileName, StringComparison.OrdinalIgnoreCase))
                    return row;

            return null;
        }
    }
}