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
        Description = "Sammenligner to datatabeller med filer ved hjælp af en valgt sammenligningsstrategi og returnerer en tabel med resultaterne."
    )]
    public class Orchestrator : ActionBase
    {
    //  Input arguments

        [InputArgument(
            Order = 1,
            Name = "FirstFilesTable",
            Description = "En datatabel med information om det første sæt filer. Tabellen skal indeholde:\n" +
                          "- en kolonne \"FileName\" med filnavne (med eller uden filendelsen)\n" +
                          "- en kolonne \"Value\" med værdier til den valgte sammenligningsstrategi"
        )]
        public DataTable FirstFilesTable { get; set; }

        [InputArgument(
            Order = 2,
            Name = "SecondFilesTable",
            Description = "En datatabel med information om det andet sæt filer. Skal have samme struktur som FirstFilesTable."
        )]
        public DataTable SecondFilesTable { get; set; }

        // Strategy is of enum type to get type-safety and show as dropdown in PAD
        [InputArgument(
            Order = 3,
            Name = "SammenligningsStrategi",
            Description = "Vælg hvordan filer skal sammenlignes:\n " +
            "- ContentHash: Sammenligning af content hashes\n" +
            "- DateTime: Sammenligning af to tidspunkter med dato og evt. klokkeslet (dansk format prioriteres)\n" +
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

            // Step 5: Set the ResultMessage based on the comparison results
            if (string.IsNullOrEmpty(ResultMessage))
            {
                ResultMessage = $"{ResultsTable.Rows.Count} filer markeret til upload via strategien '{StrategySelector.ToString()}'.";

                //$"Total antal filer i første tabel er {FirstFilesTable.Rows.Count} og {SecondFilesTable.Rows.Count} i anden tabel.\n" +
                //$"Der er fundet {ResultsTable.Rows.Count} antal filpar via strategien '{Strategy.ToString()}\n" +
                //$"{ResultsTable.Rows.Contains("True")}'.";
            }
        }
    }
}