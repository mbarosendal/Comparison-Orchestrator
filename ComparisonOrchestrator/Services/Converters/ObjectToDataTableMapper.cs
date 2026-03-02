using ComparisonOrchestrator.Models.Output;
using System.Collections.Generic;
using System.Data;

namespace ComparisonOrchestrator.Services.Converters
{
    public static class ObjectToDataTableMapper
    {
        public static DataTable ToDataTable(List<ResultModel> results)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("FileName", typeof(string));
            dt.Columns.Add("FileExists", typeof(bool));
            dt.Columns.Add("ShouldUpload", typeof(bool));
            dt.Columns.Add("Reason", typeof(string));

            // 

            foreach (var r in results)
            {
                var row = dt.NewRow();
                row["FileName"] = r.FileName;
                row["FileExists"] = r.FileExists;
                row["ShouldUpload"] = r.ShouldUpload;
                row["Reason"] = r.Reason;
                dt.Rows.Add(row);
            }

            return dt;
        }
    }
}