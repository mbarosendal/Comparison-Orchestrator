using ComparisonOrchestrator.Models.Output;
using ComparisonOrchestrator.Services.Comparison;
using ComparisonOrchestrator.Services.Converters;
using ComparisonOrchestrator.Services.Strategy;
using System;
using System.Data;

namespace LocalTest.Tests
{
    public static class ContentHashTest
    {
        public static void Run()
        {
            Console.WriteLine("=== RUNNING CONTENT HASH STRATEGY TEST ===");

            DataTable src = BuildSourceTable();
            DataTable dst = BuildDestinationTable();

            var request = DataTableToObjectMapper.BuildRequest(src, dst, "ContentHash");
            var strategy = StrategyFactory.Create(request.ComparisonMode);

            var service = new ComparisonService(strategy);
            var results = service.Compare(request.Files);

            PrintResults(results);
        }

        // ---------------------------------------------------------
        // BUILD MOCK SOURCE TABLE
        // ---------------------------------------------------------
        private static DataTable BuildSourceTable()
        {
            var dt = new DataTable();
            dt.Columns.Add("FileName");
            dt.Columns.Add("Value");

            dt.Rows.Add("A.txt", "HASH1");
            dt.Rows.Add("B.txt", "HASH2");
            dt.Rows.Add("C.txt", "HASH3");
            dt.Rows.Add("D.txt", "hash4");
            dt.Rows.Add("E.txt", "HASH5 ");

            return dt;
        }

        // ---------------------------------------------------------
        // BUILD MOCK DESTINATION TABLE
        // ---------------------------------------------------------
        private static DataTable BuildDestinationTable()
        {
            var dt = new DataTable();
            dt.Columns.Add("FileName");
            dt.Columns.Add("Value");

            dt.Rows.Add("A.txt", "HASH1");     // same hash         = don't upload
            dt.Rows.Add("B.txt", "OLDHASH");   // different hash    = should upload
                                               // missing C.txt     = should upload
            dt.Rows.Add("D.txt", "HASH4");     // different casing  = don't upload
            dt.Rows.Add("E.txt", "HASH5");     // trailing space    = should upload

            return dt;
        }

        // ---------------------------------------------------------
        // PRINT RESULTS
        // ---------------------------------------------------------
        private static void PrintResults(System.Collections.Generic.List<ResultModel> results)
        {
            Console.WriteLine("\nFILE COMPARISON RESULTS:");
            Console.WriteLine("--------------------------------------------------------------");
            Console.WriteLine($"{"FileName",-20} | {"Exists",-6} | {"Upload",-6} | Reason");
            Console.WriteLine("--------------------------------------------------------------");

            foreach (var r in results)
            {
                Console.WriteLine(
                    $"{r.FileName,-20} | {r.FileExists,-6} | {r.ShouldUpload,-6} | {r.Reason}");
            }

            Console.WriteLine("--------------------------------------------------------------");
        }
    }
}