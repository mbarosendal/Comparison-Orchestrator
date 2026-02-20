using ComparisonOrchestrator.Models.Output;
using ComparisonOrchestrator.Services.Comparison;
using ComparisonOrchestrator.Services.Mappers;
using ComparisonOrchestrator.Services.Strategy;
using System.Data;

namespace LocalTest
{
    class Program
    {
        static void Main(string[] args)
        {
            bool TestsChosen = false;

            //RunContentHashTest(); TestsChosen = true;
            //Console.WriteLine("\n---------------------------------------------\n");
            //RunDateTimeTest(); TestsChosen = true;

            if (TestsChosen == false)
                Console.WriteLine("Tests are commented out. Uncomment in Program.cs to run desired tests.");

            Console.WriteLine("\n\nPress ENTER to exit...");
            Console.ReadLine();
        }

        // ------------------------------------------------------------------
        // CONTENT HASH TEST
        // ------------------------------------------------------------------
        static void RunContentHashTest()
        {
            Console.WriteLine("=== RUNNING CONTENT HASH STRATEGY TEST ===");

            // Build mock DataTables
            DataTable src = BuildSourceTable_Hash();
            DataTable dst = BuildDestinationTable_Hash();

            // Build request
            var request = DataTableToObjectMapper.BuildRequest(src, dst, "ContentHash");

            // Select strategy
            var strategy = StrategyFactory.Create(request.ComparisonMode);

            // Run comparison
            var service = new ComparisonService(strategy);
            var results = service.Compare(request.Files);

            // Dump results
            Console.WriteLine($"Strategy: {request.ComparisonMode}");
            PrintResults(results);
        }

        // ------------------------------------------------------------------
        // LAST MODIFIED (DATETIME) TEST
        // ------------------------------------------------------------------
        static void RunDateTimeTest()
        {
            Console.WriteLine("=== RUNNING LASTMODIFIED STRATEGY TEST ===");

            DataTable src = BuildSourceTable_LastModified();
            DataTable dst = BuildDestinationTable_LastModified();

            var request = DataTableToObjectMapper.BuildRequest(src, dst, "LastModified");

            var strategy = StrategyFactory.Create(request.ComparisonMode);

            var service = new ComparisonService(strategy);
            var results = service.Compare(request.Files);

            Console.WriteLine($"Strategy: {request.ComparisonMode}");
            PrintResults(results);
        }

        // ------------------------------------------------------------------
        // PRINT RESULTS HELPER
        // ------------------------------------------------------------------
        static void PrintResults(System.Collections.Generic.List<ResultModel> results)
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

        // ------------------------------------------------------------------
        // MOCK TABLES FOR CONTENT HASH STRATEGY
        // ------------------------------------------------------------------
        static DataTable BuildSourceTable_Hash()
        {
            var dt = new DataTable();
            dt.Columns.Add("FileName");
            dt.Columns.Add("Value");

            dt.Rows.Add("A.txt", "HASH1");
            dt.Rows.Add("B.txt", "HASH2");
            dt.Rows.Add("C.txt", "HASH3");

            return dt;
        }

        static DataTable BuildDestinationTable_Hash()
        {
            var dt = new DataTable();
            dt.Columns.Add("FileName");
            dt.Columns.Add("Value");

            dt.Rows.Add("A.txt", "HASH1");     // same
            dt.Rows.Add("B.txt", "OLDHASH");   // different
            // C.txt is missing

            return dt;
        }

        // ------------------------------------------------------------------
        // MOCK TABLES FOR DATETIME STRATEGY
        // ------------------------------------------------------------------
        static DataTable BuildSourceTable_LastModified()
        {
            var dt = new DataTable();
            dt.Columns.Add("FileName");
            dt.Columns.Add("Value"); // will contain timestamps as strings

            // Various datetime formats in source table 
            dt.Rows.Add("A.txt", "2026-02-18");                 // ISO date
            dt.Rows.Add("B.txt", "2026-02-18T14:35:22");        // ISO datetime T
            dt.Rows.Add("C.txt", "18.02.2026 22:38");           // EU format with HH:mm
            dt.Rows.Add("D.txt", "02/18/2026 10:15 PM");        // US datetime
            dt.Rows.Add("E.txt", "2026-02-18 14:00:00");        // ISO w/ space
            dt.Rows.Add("F.txt", "INVALID_DATA");               // intentionally invalid

            return dt;
        }

        static DataTable BuildDestinationTable_LastModified()
        {
            var dt = new DataTable();
            dt.Columns.Add("FileName");
            dt.Columns.Add("Value");

            // Various datetime formats in destination table
            dt.Rows.Add("A.txt", "2026-01-10");                 // For A → older date → should upload            
            dt.Rows.Add("B.txt", "2026-02-10T09:00:00");        // For B → older datetime → should upload            
            dt.Rows.Add("C.txt", "19.02.2026 00:00");           // For C → newer than source → no upload            
            dt.Rows.Add("D.txt", "02/18/2026 10:15 PM");        // For D → same time → no upload            
            dt.Rows.Add("E.txt", "");                           // For E → missing destination value → should upload
            // F.txt not included → missing destination

            return dt;
        }
    }
}