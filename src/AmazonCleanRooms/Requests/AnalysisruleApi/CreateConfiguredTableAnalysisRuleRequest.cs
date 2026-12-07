using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.AnalysisruleApi;

/// <summary>
/// The inputs of the CreateConfiguredTableAnalysisRule operation.
/// </summary>
public sealed record CreateConfiguredTableAnalysisRuleRequest
{
    /// <summary>
    /// The identifier for the configured table to create the analysis rule for. Currently accepts the configured table ID.
    /// </summary>
    public required string ConfiguredTableIdentifier { get; init; }

    public ConfiguredTablesAnalysisRuleRequest? Body { get; init; }
}
