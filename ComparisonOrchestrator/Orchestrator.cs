using ComparisonOrchestrator.Models.Input;
using ComparisonOrchestrator.Models.Output;
using ComparisonOrchestrator.Services.Comparison;
using ComparisonOrchestrator.Services.Converters;
using ComparisonOrchestrator.Services.Strategy;
using Microsoft.PowerPlatform.PowerAutomate.Desktop.Actions.SDK;
using Microsoft.PowerPlatform.PowerAutomate.Desktop.Actions.SDK.Attributes;
using System;
using System.Collections.Generic;
using System.Data;

public enum StrategyType
{
    ContentHash,
    LastModified,
    Version
}

namespace ComparisonOrchestrator
{
    [Action(
        Id = "CompareFilesOrchestrator",
        //Name = "File Comparison Orchestrator",
        Description = "Compares two data tables with files using the selected comparison strategy and returns a table with the results of the comparison."
    )]
    public class Orchestrator : ActionBase
    {
        //  Input arguments

        [InputArgument(
            Order = 1,
            Name = "SourceFilesTable",
            Description = "A data table representing files in the source folder. Must contain: " +
            "\n- a \"FileName\" column with file names with or without the file extension" +
            "\n- a \"Value\" column with values for the chosen comparison strategy"
        )]
        public DataTable SourceFilesTable { get; set; }

        [InputArgument(
            Order = 2,
            Name = "DestinationFilesTable",
            Description = "A data table representing files in the destination folder. Must contain the same structure as the SourceFilesTable."
        )]
        public DataTable DestinationFilesTable { get; set; }

        // Explain default mode when developed... use DefaultValue("Developer") ?
        [InputArgument(
            Order = 3,
            Name = "ComparisonStrategy",
            Description = "By what value the files in each data table should be compared. Supported values include comparison by: 'ContentHash' and by 'LastModified'. If not provided defaults to <not-implemented>"
        )]
        public string StrategyName { get; set; } = "DefaultStrategy";

        //  Output arguments

        [OutputArgument(
            Name = "ResultMessage",
            Description = "Status message summarizing the comparison results or troubleshooting."
        )]
        public string ResultMessage { get; set; }

        [OutputArgument(
            Name = "FilesToUpload",
            Description = "A data table containing files that require upload based on comparison results."
        )]
        public DataTable FilesToUpload { get; set; }

        //  Execute (ENTRY POINT)

        public override void Execute(ActionContext context)
        {
            // Guard clauses to ensure data is valid before processing
            // throw ActionException to actually stop PAD execution and return message to user ?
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

            List<string> supportedStrategies = new List<string> { "ContentHash", "LastModified" };

            if (!supportedStrategies.Contains(StrategyName))
            {
                ResultMessage = $"Unsupported comparison strategy '{StrategyName}'. Supported strategies are: {string.Join(", ", supportedStrategies)}.";
                throw new ArgumentException(ResultMessage, nameof(StrategyName));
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

            if (string.IsNullOrEmpty(ResultMessage))
            {
                ResultMessage =
                    $"{FilesToUpload.Rows.Count} files identified for upload using comparison by '{StrategyName}'.";
                // maybe do a count of files that exist, that don't require upload and that will be uploaded out of how many files for a more complete message ?
            }
        }
    }
}