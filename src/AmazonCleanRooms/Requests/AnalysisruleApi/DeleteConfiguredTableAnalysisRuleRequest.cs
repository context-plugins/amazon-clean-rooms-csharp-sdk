using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Requests.AnalysisruleApi;

/// <summary>
/// The inputs of the DeleteConfiguredTableAnalysisRule operation.
/// </summary>
public sealed record DeleteConfiguredTableAnalysisRuleRequest
{
    /// <summary>
    /// The unique identifier for the configured table that the analysis rule applies to. Currently accepts the configured table ID.
    /// </summary>
    public required string ConfiguredTableIdentifier { get; init; }

    /// <summary>
    /// The analysis rule type to be deleted. Configured table analysis rules are uniquely identified by their configured table identifier and analysis rule type.
    /// </summary>
    public required AnalysisRuleTypeVariantUrhsjb AnalysisRuleType { get; init; }
}
