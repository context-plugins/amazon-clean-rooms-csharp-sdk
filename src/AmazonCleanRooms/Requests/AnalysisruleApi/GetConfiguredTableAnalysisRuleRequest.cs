using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Requests.AnalysisruleApi;

/// <summary>
/// The inputs of the GetConfiguredTableAnalysisRule operation.
/// </summary>
public sealed record GetConfiguredTableAnalysisRuleRequest
{
    /// <summary>
    /// The unique identifier for the configured table to retrieve. Currently accepts the configured table ID.
    /// </summary>
    public required string ConfiguredTableIdentifier { get; init; }

    /// <summary>
    /// The analysis rule to be retrieved. Configured table analysis rules are uniquely identified by their configured table identifier and analysis rule type.
    /// </summary>
    public required AnalysisRuleTypeVariantUrhsjb AnalysisRuleType { get; init; }
}
