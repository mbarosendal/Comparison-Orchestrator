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
            var strategy = StrategyFactory.Create(request.Strategy);

            var service = new ComparisonService(strategy);
            var results = service.Compare(request.Files);

            PrintResults(results);
        }

        // ---------------------------------------------------------
        // BUILD MOCK SOURCE TABLE (SRC)
        // ---------------------------------------------------------
        private static DataTable BuildSourceTable()
        {
            var dt = new DataTable();
            dt.Columns.Add("FileName");
            dt.Columns.Add("Value");

            // 1) BASIC / CASE / SPACES
            dt.Rows.Add("A.txt", "HASH1");         // exact match case
            dt.Rows.Add("B.txt", "HASH2");         // destination different
            dt.Rows.Add("C.txt", "HASH3");         // destination missing
            dt.Rows.Add("D.txt", "hash4");         // lowercase
            dt.Rows.Add("E.txt", "HASH5 ");        // trailing space
            dt.Rows.Add("F.txt", "  HASH6");       // leading space
            dt.Rows.Add("G.txt", "HaSh7");         // mixed case
            dt.Rows.Add("H.txt", "HASH-8");        // non-hex char

            dt.Rows.Add("I.txt", "");              // empty (invalid)
            dt.Rows.Add("J.txt", "   ");           // whitespace (invalid)
            dt.Rows.Add("Z.txt", null);            // null (invalid)

            // 2) HEX-LIKE (MD5)
            dt.Rows.Add("K.txt", "5D41402ABC4B2A76B9719D911017C592");
            dt.Rows.Add("L.txt", "5d41402abc4b2a76b9719d911017c592"); // same as K, different case

            // 3) HEX-LIKE (SHA1-ish, 40 chars)
            dt.Rows.Add("M.txt", "2FD4E1C67A2D28FCED849EE1BB76E7391B93EB12"); // same but different case

            // 4) Different MD5
            dt.Rows.Add("N.txt", "9E107D9D372BB6826BD81D3542A419D6");

            // 5) Similar but different-length hex
            dt.Rows.Add("O.txt", "5D41402ABC4B2A76B9719D911017C59200");

            // 6) BASE64
            dt.Rows.Add("P.txt", "YWJjZGVmZw==");
            dt.Rows.Add("Q.txt", "YWJjZGVmZw== ");   // trailing space
            dt.Rows.Add("R.txt", "YWJjZGVmZw");      // no padding (raw compare)

            // 7) SHA-256 length (64 hex)
            dt.Rows.Add("S.txt", "E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855");
            dt.Rows.Add("T.txt", "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855");

            // 8) SPECIAL FILENAMES
            dt.Rows.Add(" U.txt", "HASHU");      // leading space
            dt.Rows.Add("V .txt", "HASHV");      // space before extension
            dt.Rows.Add("W.txt ", "HASHW");      // trailing space name is different from file W.txt
            dt.Rows.Add("X(1).txt", "HASHX1");   // parentheses
            dt.Rows.Add("Y-β.txt", "HASHY");     // unicode char beta

            // 9) DUPLICATES IN SOURCE (mapper should take last)
            dt.Rows.Add("Dup.txt", "SRC_HASH_1");
            dt.Rows.Add("Dup.txt", "SRC_HASH_2");

            return dt;
        }

        // ---------------------------------------------------------
        // BUILD MOCK DESTINATION TABLE (DST)
        // ---------------------------------------------------------
        private static DataTable BuildDestinationTable()
        {
            var dt = new DataTable();
            dt.Columns.Add("FileName");
            dt.Columns.Add("Value");

            // 1) BASIC / CASE / SPACES
            dt.Rows.Add("A.txt", "HASH1");       // same → no upload
            dt.Rows.Add("B.txt", "OLDHASH");     // different → upload
                                                 // C.txt missing → upload
            dt.Rows.Add("D.txt", "HASH4");       // same ignoring case → no upload
            dt.Rows.Add("E.txt", "HASH5");       // trimmed equal → no upload
            dt.Rows.Add("F.txt", "HASH6");       // leading trimmed equal → no upload
            dt.Rows.Add("G.txt", "HASH7");       // mixed case equal → no upload
            dt.Rows.Add("H.txt", "HASH8");       // "HASH-8" != "HASH8" → upload

            dt.Rows.Add("I.txt", "XYZ");         // src empty → upload
            dt.Rows.Add("J.txt", "XYZ");         // src all whitespace → upload
            dt.Rows.Add("Z.txt", "XYZ");         // src null → upload

            // 2) HEX-LIKE (MD5)
            dt.Rows.Add("K.txt", "5d41402abc4b2a76b9719d911017c592"); // equal ignoring case → no upload
            dt.Rows.Add("L.txt", "5D41402ABC4B2A76B9719D911017C592"); // equal ignoring case → no upload

            // 3) SHA1-like
            dt.Rows.Add("M.txt", "2fd4e1c67a2d28fced849ee1bb76e7391b93eb12"); // equal → no upload

            // 4) Different from N.txt
            dt.Rows.Add("N.txt", "5D41402ABC4B2A76B9719D911017C592"); // differs → upload

            // 5) O.txt length mismatch
            dt.Rows.Add("O.txt", "5D41402ABC4B2A76B9719D911017C592"); // differs → upload

            // 6) BASE64
            dt.Rows.Add("P.txt", "YWJjZGVmZw=="); // equal → no upload
            dt.Rows.Add("Q.txt", "YWJjZGVmZw=="); // equal → no upload
            dt.Rows.Add("R.txt", "YWJjZGVmZw=="); // mismatch → upload

            // 7) SHA-256
            dt.Rows.Add("S.txt", "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855"); // equal → no upload
            dt.Rows.Add("T.txt", "E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855"); // equal → no upload

            // 8) SPECIAL FILENAMES
            dt.Rows.Add(" U.txt", "HASHU");        // equal name → no upload
            dt.Rows.Add("V .txt", "HASHV_OLD");    // mismatch → upload
            dt.Rows.Add("W.txt", "HASHW");         // source file is "W.txt " → mismatch file name → missing → upload
            dt.Rows.Add("X(1).txt", "HASHX1");     // equal  → no upload
            dt.Rows.Add("Y-β.txt", "hashy");       // equal ignoring case  → no upload

            // 9) DUPLICATES IN DEST
            dt.Rows.Add("Dup.txt", "DST_HASH_A");  // → upload
            dt.Rows.Add("Dup.txt", "DST_HASH_B");  // → upload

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