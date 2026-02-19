using System;
using System.Data;
using System.Collections.Generic;
using Modules.FileComparison.Request;

namespace Modules.FileComparison.Services
{
    public static class DataTableToObjectMapper
    {
        public static CompareRequest BuildRequest(
            DataTable source,
            DataTable destination,
            string strategyName)
        {
            var request = new CompareRequest
            {
                ComparisonMode = strategyName,
                Files = new List<FilePair>()
            };

            foreach (DataRow srcRow in source.Rows)
            {
                string file = srcRow["FileName"]?.ToString();
                string srcValue = srcRow["Value"]?.ToString();

                DataRow destRow = FindByName(destination, file);
                string destValue = destRow?["Value"]?.ToString();

                var filePair = new FilePair
                {
                    FileName = file,
                    Source = new FileMetadata
                    {
                        FileName = file,
                        Value = srcValue
                    },
                    Destination = destRow == null ? null : new FileMetadata
                    {
                        FileName = file,
                        Value = destValue
                    }
                };

                request.Files.Add(filePair);
            }

            return request;
        }

        private static DataRow FindByName(DataTable table, string fileName)
        {
            foreach (DataRow row in table.Rows)
                if (row["FileName"].ToString().Equals(fileName, StringComparison.OrdinalIgnoreCase))
                    return row;

            return null;
        }
    }
}