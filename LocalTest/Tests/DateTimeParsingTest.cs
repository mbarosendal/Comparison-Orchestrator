using ComparisonOrchestrator.Models.Output;
using ComparisonOrchestrator.Services.Comparison;
using ComparisonOrchestrator.Services.Converters;
using ComparisonOrchestrator.Services.Strategy;
using System;
using System.Data;

namespace LocalTest.Tests
{
    public static class DateTimeParsingTest
    {
        public static void Run()
        {
            Console.WriteLine("=== RUNNING DATETIME STRATEGY DATETIME PARSING TEST ===");

            DataTable src = BuildSourceTable();
            DataTable dst = BuildDestinationTable();

            var request = DataTableToObjectMapper.BuildRequest(src, dst, "DateTime");
            var strategy = StrategyFactory.Create(request.Strategy);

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
                        
            dt.Rows.Add("A.txt", "2026-02-18");                     // ISO
            dt.Rows.Add("B.txt", "2026-02-18T14:35:22");            // ISO-T
            dt.Rows.Add("C.txt", "18.02.2026 22:38");               // EU
            dt.Rows.Add("D.txt", "02/18/2026 10:15 PM");            // US
            dt.Rows.Add("E.txt", "2026-02-18 14:00:00");            // ISO with space
            dt.Rows.Add("F.txt", "20. feb 2026 17:24");             // Danish abbreviated
            dt.Rows.Add("G.txt", "20. februar 2026, 17:24");        // full Danish
            dt.Rows.Add("H.txt", "INVALID");                        // source invalid format
            dt.Rows.Add("I.txt", "2026-02-18 14:00:00");            // destination invalid format
            dt.Rows.Add("J.txt", "19.02.2026 00:00 ");              // trailing space
            dt.Rows.Add("K.txt", "19. FEB 2026 17:24");             // capital case vs lower case
            dt.Rows.Add("L.txt", "2026-01-10");                     // missing destination file     
            dt.Rows.Add("M.txt", "11. jan 2026");                   // cross format comparison
            dt.Rows.Add("N.txt", "03-02-2026");                     // vague date format - DA format (DD.MM.YYYY) equals 3rd of February vs 2nd of March in destination
            dt.Rows.Add("O.txt", "02-03-2026");                     // vague date format reversed
            dt.Rows.Add("P .txt ", "2026-02-19T14:35:22Z");         // trailing space in filename should be considered a different file
            dt.Rows.Add("MidnightChanged.txt", "2025-02-12");       // missing source timestamp (Dalux format)
            dt.Rows.Add("MidnightChanged2.txt", "2025-02-12");      // missing source and destination timestamp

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

            dt.Rows.Add("A.txt", "2026-01-10");                     // source is newer              = should upload
            dt.Rows.Add("B.txt", "2026-02-10T09:00:00");            // source is newer              = should upload
            dt.Rows.Add("C.txt", "19.02.2026 00:00");               // source is older              = don't upload
            dt.Rows.Add("D.txt", "02/18/2026 10:15 PM");            // same time                    = don't upload
            dt.Rows.Add("E.txt", "");                               // missing destination          = should upload
            dt.Rows.Add("F.txt", "19. feb 2026 17:24");             // source is newer              = should upload
            dt.Rows.Add("G.txt", "20. februar 2026, 17:24");        // same time                    = don't upload
            dt.Rows.Add("H.txt", "2026-02-18");                     // invalid source format        = should upload
            dt.Rows.Add("I.txt", "INVALID");                        // invalid destination format   = should upload
            dt.Rows.Add("J.txt", "18.02.2026 00:00");               // source is newer              = should upload
            dt.Rows.Add("K.txt", "19. feb 2026 16:24");             // source is newer              = should upload
            dt.Rows.Add("", "2026-01-15");                          // missing destination          = should upload
            dt.Rows.Add("M.txt", "2026-01-10");                     // source is newer              = should upload
            dt.Rows.Add("N.txt", "02-03-2026");                     // source is older              = don't upload (due to DA format)               should Danish format be prioritized? Probably
            dt.Rows.Add("O.txt", "03-02-2026");                     // source is newer              = should upload (due to DA format)
            dt.Rows.Add("P.txt", "2026-02-18T14:35:22Z");           // source is newer              = should upload                                 should trailing spaces in filename be trimmed? Probably not?
            dt.Rows.Add("MidnightChanged.txt", "2025-02-12T09:04:30Z");    // source is newer              = should upload                                 introduced a NormalizeMidnight function to change source tables with ToD 00:00 to 23:59, meaning files of the same date always get transferred (fix for Dalux to ACC sync)
            dt.Rows.Add("MidnightChanged2.txt", "2025-02-12");              
            return dt;
        }

        // ---------------------------------------------------------
        // PRINT RESULTS
        // ---------------------------------------------------------

        private static void PrintResults(
            System.Collections.Generic.List<ResultModel> results)
        {
            Console.WriteLine("\nRESULTS:");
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