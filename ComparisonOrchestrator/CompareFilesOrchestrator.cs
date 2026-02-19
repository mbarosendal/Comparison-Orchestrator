using ComparisonOrchestrator.Services.Comparison;
using Microsoft.PowerPlatform.PowerAutomate.Desktop.Actions.SDK;
using Microsoft.PowerPlatform.PowerAutomate.Desktop.Actions.SDK.Attributes;
using Modules.FileComparison.Engine;
using Modules.FileComparison.Mappers;
using Modules.FileComparison.Request;
using Modules.FileComparison.Result;
using Modules.FileComparison.Services;
using System;
using System.Collections.Generic;
using System.Data;

namespace Modules.FileComparison
{
    // Explain the expected format of the data tables in input and output here!
    [Action(
        Id = "CompareFilesOrchestrator",
        //Name = "File Comparison Orchestrator",
        Description = "Compares two data tables of information about files using the selected comparison mode and returns results of the comparison."
    )]
    public class CompareFilesOrchestrator : ActionBase
    {
    //  Input arguments

        [InputArgument(
            Name = "Source Files Table",
            Description = "A data table representing files in the source folder. Must contain at least a FileName column and a Value column (e.g., hash, timestamp, or JSON)."
        )]
        public DataTable SourceFilesTable { get; set; }

        [InputArgument(
            Name = "Destination Files Table",
            Description = "A data table representing files in the destination folder. Must contain the same structure as the Source Files Table."
        )]
        public DataTable DestinationFilesTable { get; set; }

        [InputArgument(
            Name = "Strategy Name",
            Description = "The comparison mode to use. Supported values include 'ContentHash' and 'LastModified'."
        )]
        public string StrategyName { get; set; } = "DefaultStrategy";

    //  Output arguments

        [OutputArgument(
            Name = "Result Message",
            Description = "Status message summarizing the comparison results."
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
            // Guard clauses to ensure input data is valid before processing
            if (SourceFilesTable == null)
                throw new ArgumentNullException(nameof(SourceFilesTable));

            if (DestinationFilesTable == null)
                throw new ArgumentNullException(nameof(DestinationFilesTable));

            // Step 1: Convert input data tables and strategy name into a structured request object for the comparison
            CompareRequest request = DataTableToObjectMapper.BuildRequest(
                SourceFilesTable,
                DestinationFilesTable,
                StrategyName
            );

            // Step 2: Select the appropriate comparison strategy based on the request
            var strategy = StrategyFactory.Create(request.ComparisonMode);

            // Step 3: Run the comparison and get results
            var comparisonService = new ComparisonService(strategy);
            List<ResultModel> results = comparisonService.Compare(request.Files);

            // Step 4: Convert the results back into a data table
            FilesToUpload = ObjectToDataTableMapper.ToDataTable(results);

            // Step 5: Final output message for troubleshooting


            ResultMessage =
                $"{FilesToUpload.Rows.Count} files identified for upload using strategy '{StrategyName}'.";
        }
    }
}