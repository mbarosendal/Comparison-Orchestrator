using ComparisonOrchestrator.Models.Input;
using ComparisonOrchestrator.Models.Output;
using ComparisonOrchestrator.Services.Comparison;
using ComparisonOrchestrator.Services.Mappers;
using ComparisonOrchestrator.Services.Strategy;
using Microsoft.PowerPlatform.PowerAutomate.Desktop.Actions.SDK;
using Microsoft.PowerPlatform.PowerAutomate.Desktop.Actions.SDK.Attributes;
using System;
using System.Collections.Generic;
using System.Data;

namespace ComparisonOrchestrator
{
    [Action(
        Id = "CompareFilesOrchestrator",
        //Name = "File Comparison Orchestrator",
        Description = "Compares two data tables with information about files using the selected comparison strategy and returns results of the comparison."
    )]
    public class Orchestrator : ActionBase
    {
        //  Input arguments

        [InputArgument(
            Name = "Source Files Table",
            Description = "A data table representing files in the source folder. Must contain at least a FileName column and a Value column (containing values for .contentHash or .lastModified)."
        )]
        public DataTable SourceFilesTable { get; set; }

        [InputArgument(
            Name = "Destination Files Table",
            Description = "A data table representing files in the destination folder. Must contain the same structure as the Source Files Table."
        )]
        public DataTable DestinationFilesTable { get; set; }

        // Explain default mode when developed...
        [InputArgument(
            Name = "Comparison strategy",
            Description = "By what value the files in each data table should be compared. Supported values include comparison by: 'ContentHash' and by 'LastModified'. If not provided defaults to <not-implemented>"
        )]
        public string StrategyName { get; set; } = "DefaultStrategy";

        //  Output arguments

        [OutputArgument(
            Name = "Result Message",
            Description = "Status message summarizing the comparison results or troubleshooting."
        )]
        public string ResultMessage { get; set; }

        [OutputArgument(
            Name = "Files To Upload",
            Description = "A data table containing files that require upload based on comparison results."
        )]
        public DataTable FilesToUpload { get; set; }

        //  Execute (ENTRY POINT)

        public override void Execute(ActionContext context)
        {
            // Guard clauses to ensure data is valid before processing
            if (SourceFilesTable == null)
            { 
                ResultMessage = "Source Files Table is null. Please provide a valid data table for source files.";
                throw new ArgumentNullException(nameof(SourceFilesTable));
            }

            if (DestinationFilesTable == null)
            { 
                ResultMessage = "Destination Files Table is null. Please provide a valid data table for destination files.";
                throw new ArgumentNullException(nameof(DestinationFilesTable));
            }

            // Step 1: Convert input data tables and strategy name into a structured request object for the comparison
            CompareRequest request = DataTableToObjectMapper.BuildRequest(
                SourceFilesTable,
                DestinationFilesTable,
                StrategyName
            );

            // Step 2: Select the appropriate comparison strategy based on the request
            var strategy = StrategyFactory.Create(request.ComparisonMode);

            // Step 3: Run the comparison on the two tables and get results
            var comparisonService = new ComparisonService(strategy);
            List<ResultModel> results = comparisonService.Compare(request.Files);

            // Step 4: Convert the results back into a data table
            FilesToUpload = ObjectToDataTableMapper.ToDataTable(results);

            // Step 5: Final output message for troubleshooting
            // ....

            ResultMessage =
                $"{FilesToUpload.Rows.Count} files identified for upload using strategy '{StrategyName}'.";
        }
    }
}