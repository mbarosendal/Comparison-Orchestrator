using ComparisonOrchestrator.Models.Input;
using ComparisonOrchestrator.Models.Output;
using ComparisonOrchestrator.Services.Comparison;
using ComparisonOrchestrator.Services.Converters;
using ComparisonOrchestrator.Services.Strategy;
using Microsoft.PowerPlatform.PowerAutomate.Desktop.Actions.SDK;
using Microsoft.PowerPlatform.PowerAutomate.Desktop.Actions.SDK.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;

//public enum StrategyType
//{
//    ContentHash,
//    DateTime,
//    Version
//}

namespace ComparisonOrchestrator
{
    [Action(
        Id = "CompareFilesOrchestrator",
        Description = "Sammenligner to datatabeller med filer ved hjælp af en valgt sammenligningsstrategi og returnerer en tabel med resultaterne." +
        "OBS: Resultatet af sammenligning prioriterer filer fra den første tabel (FirstFilesTable), fx " +
        "Sammenligning ved DateTime: \"Er filen nyere?\" " +
        "Resultat: True (filen fra første tabel er nyere)"
    )]
    public class FileComparison : ActionBase
    {
    //  Input arguments

        [InputArgument(
            Order = 1,
            Name = "FirstFilesTable",
            Description = "En datatabel med information om det første sæt filer. Tabellen skal indeholde:\n" +
                          "- en kolonne \"FileName\" med filnavne (med eller uden filendelsen)\n" +
                          "- en kolonne \"Value\" med værdier til den valgte sammenligningsstrategi\n\n"                          
        )]
        public DataTable FirstFilesTable { get; set; }

        [InputArgument(
            Order = 2,
            Name = "SecondFilesTable",
            Description = "En datatabel med information om det andet sæt filer. Skal have samme struktur som FirstFilesTable."
        )]
        public DataTable SecondFilesTable { get; set; }

        [InputArgument(
            Order = 3,
            Name = "ComparisonStrategy",
            Description = "Vælg hvordan filer skal sammenlignes:\n " +
            "- DateTime: Sammenligning af to tidspunkter med dato og evt. klokkeslet (dansk format prioriteres)\n" +
            "- ContentHash: Sammenligning af content hashes (case-insensitive)\n" +
            "- Version: Alfanumerisk sammenligning af versioner (fx version 'A', '1', '1.2', '1.00.01').",
            SuggestedValues = new string[] { "DateTime", "ContentHash", "Version" } // Will make the strategy a dropdown list in PAD
        )]
        [DefaultValue("DateTime")]
        public string StrategySelector { get; set; }

    //  Output arguments

        [OutputArgument(
            Name = "ResultMessage",
            Description = "Statusmeddelelse, der opsummerer sammenligningsresultaterne eller giver fejlsøgningsinformation."
        )]
        public string ResultMessage { get; set; }

        [OutputArgument(
            Name = "ResultsTable",
            Description = "En datatabel med sammenligningsresultaterne til filerne fra de to tabeller.\n" +
            "- ContentHash: Er de to strings ens?\n" +
            "- DateTime: Er tidspunktet på første fil nyere end den anden fil?\n" +
            "- Version: Er versionen på første fil højere end den anden fil?"
        )]
        public DataTable ResultsTable { get; set; }

        public override void Execute(ActionContext context)
        {
            if (FirstFilesTable == null)
            {
                ResultMessage = "Første tabel (FirstFilesTable) er null. Angiv en gyldig datatabel for det første sæt filer.";
                throw new ArgumentNullException(nameof(FirstFilesTable));
            }

            if (SecondFilesTable == null)
            {
                ResultMessage = "Anden tabel (SecondFilesTable) er null. Angiv en gyldig datatabel for det andet sæt filer.";
                throw new ArgumentNullException(nameof(SecondFilesTable));
            }

            // Step 1: Convert input DataTables to a CompareRequest object using the mapper
            CompareRequest request = DataTableToObjectMapper.BuildRequest(
                FirstFilesTable,
                SecondFilesTable,
                StrategySelector.ToString()
            );

            // Step 2: Create the appropriate comparison strategy based on the selected enum value
            var strategy = StrategyFactory.Create(request.Strategy);

            // Step 3: Perform the comparison using the ComparisonService
            var comparisonService = new ComparisonService(strategy);
            List<ResultModel> results = comparisonService.Compare(request.Files);

            // Step 4: Convert the list of ResultModel objects back to a DataTable for output
            ResultsTable = ObjectToDataTableMapper.ToDataTable(results);

            // Step 5: Set the succesful ResultMessage based on the comparison results if no issues were found
            if (string.IsNullOrEmpty(ResultMessage))
            {
                int trueCount = ResultsTable.AsEnumerable().Count(row => string.Equals(row["ShouldUpload"]?.ToString(), "True", StringComparison.OrdinalIgnoreCase));

                ResultMessage = $"Den valgte strategy var '{StrategySelector}'.\n" +
                $"Første tabel havde {FirstFilesTable.Rows.Count} rækker og anden table havde {SecondFilesTable.Rows.Count}" +
                $"{trueCount} ud af {request.Files.Count} filpar blev evalueret til True.";
            }
        }
    }
}