using System;
using System.Data;
using ComparisonOrchestrator.Services.Comparison;
using Modules.FileComparison.Mappers;
using Modules.FileComparison.Services;

namespace LocalTestHarness
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Build mock DataTables
            DataTable src = BuildSourceTable();
            DataTable dst = BuildDestinationTable();

            // 2. Build request
            var request = DataTableToObjectMapper.BuildRequest(src, dst, "ContentHash");

            // 3. Select strategy
            var strategy = StrategyFactory.Create(request.ComparisonMode);

            // 4. Run comparison via service
            var service = new ComparisonService(strategy);
            var results = service.Compare(request.Files);

            // 5. Dump results to console
            //Console.WriteLine("=== Comparison Results ===");
            //foreach (var r in results)
            //{
            //    Console.WriteLine(
            //        $"{r.FileName,-20} | Exists: {r.FileExists,-5} | Upload: {r.ShouldUpload,-5} | {r.Reason}");
            //}

            Console.ReadLine();
        }

        // Mock data for testing
        static DataTable BuildSourceTable()
        {
            var dt = new DataTable();
            dt.Columns.Add("FileName");
            dt.Columns.Add("Value");

            dt.Rows.Add("A.txt", "HASH1");
            dt.Rows.Add("B.txt", "HASH2");
            dt.Rows.Add("C.txt", "HASH3");

            return dt;
        }

        static DataTable BuildDestinationTable()
        {
            var dt = new DataTable();
            dt.Columns.Add("FileName");
            dt.Columns.Add("Value");

            dt.Rows.Add("A.txt", "HASH1");     // Same
            dt.Rows.Add("B.txt", "OLDCODE");   // Different
            // C.txt missing entirely

            return dt;
        }
    }
}