using ComparisonOrchestrator.Models.Output;
using ComparisonOrchestrator.Services.Comparison;
using ComparisonOrchestrator.Services.Converters;
using ComparisonOrchestrator.Services.Strategy;
using System;
using System.Data;

namespace LocalTest.Tests
{
    public static class VersionTest
    {
        public static void Run()
        {
            Console.WriteLine("=== RUNNING VERSION STRATEGY TEST ===");

            DataTable src = BuildSourceTable();
            DataTable dst = BuildDestinationTable();

            var request = DataTableToObjectMapper.BuildRequest(src, dst, "Version");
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

            // LETTER CASES                     THE CHALLENGE
            dt.Rows.Add("A.txt", "A");       
            dt.Rows.Add("B.txt", "B");          // lower case letter dst, "b" is considered newer than "B" according to ASCII values, but should be considered equal in a case-insensitive comparison
            dt.Rows.Add("C.txt", "Z");       
            dt.Rows.Add("D.txt", "b");          // lowercase letter src
            dt.Rows.Add("D1.txt", "Æ");         // Danish letter test, Æ should be older than Ø and Å

            // INTEGER CASES
            dt.Rows.Add("E.txt", "1");       
            dt.Rows.Add("F.txt", "10");      
            dt.Rows.Add("G.txt", "003");        // leading zero integer parsed as 3
            dt.Rows.Add("H.txt", "5000000000"); // large number

            // DECIMAL CASES
            dt.Rows.Add("I.txt", "1.22");       // dot decimal (English format)
            dt.Rows.Add("J.txt", "1,30");       // comma decimal (Danish format)
            dt.Rows.Add("K.txt", "2.0");        // decimal equivalent to integer but treated as decimal
            dt.Rows.Add("L.txt", "3,10 ");      // trailing space

            // DOTTED VERSION CASES
            dt.Rows.Add("M.txt", "1.2");       // basic dotted version
            dt.Rows.Add("N.txt", "3.10");      // 3.10 should be bigger than 3.2 (?), because 3 is the major version and 10 is the minor version, and 10 > 2
            dt.Rows.Add("O.txt", "3.2.1");     // multi-segment
            dt.Rows.Add("P.txt", "4.0.0.0");   // 4.0.0.0 should be equal to 4.0.0

            // MISMATCH / INVALID CASES
            dt.Rows.Add("Q.txt", "A1");         // invalid alphanumeric
            dt.Rows.Add("R.txt", "3..2");       // malformed dotted
            dt.Rows.Add("S.txt", "");           // empty
            dt.Rows.Add("T.txt", " ");          // whitespace
            dt.Rows.Add("U.txt", "INVALID");    // non-parsable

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

            // LETTER CASES                     EXPECTATION                 RESULT
            dt.Rows.Add("A.txt", "B");          // source is older          = don't upload
            dt.Rows.Add("B.txt", "b");          // equal                    = don't upload
            dt.Rows.Add("C.txt", "F");          // source is newer          = should upload
            dt.Rows.Add("D.txt", "B");          // equal                    = don't upload
            dt.Rows.Add("D1.txt", "Ø");         // source is older          = don't upload

            // INTEGER CASES
            dt.Rows.Add("E.txt", "2");          // source is older          = don't upload
            dt.Rows.Add("F.txt", "3");          // source is newer          = should upload
            dt.Rows.Add("G.txt", "00003");      // equal                    = don't upload
            dt.Rows.Add("H.txt", "4999999999"); // source is newer          = should upload

            // DECIMAL CASES
            dt.Rows.Add("I.txt", "1.10");       // source is newer          = should upload
            dt.Rows.Add("J.txt", "1,40");       // source is older          = don't upload
            dt.Rows.Add("K.txt", "2.00");       // equal                    = don't upload
            dt.Rows.Add("L.txt", "3,05");       // source is newer          = should upload

            // DOTTED VERSION CASES
            dt.Rows.Add("M.txt", "1.1");        // source is newer          = should upload
            dt.Rows.Add("N.txt", "3.2");        // source is newer          = should upload
            dt.Rows.Add("O.txt", "3.2.0");      // source is newer          = should upload
            dt.Rows.Add("P.txt", "4.0.0");      // source is newer          = should upload

            // MISMATCH / INVALID CASES
            dt.Rows.Add("Q.txt", "A");          // when in doubt            = should upload
            dt.Rows.Add("R.txt", "3.2");        
            dt.Rows.Add("S.txt", "2");          
            dt.Rows.Add("T.txt", "anything");   
            dt.Rows.Add("U.txt", "3.2");        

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