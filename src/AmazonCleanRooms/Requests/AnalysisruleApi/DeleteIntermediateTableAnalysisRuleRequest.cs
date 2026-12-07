using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Requests.AnalysisruleApi;

/// <summary>
/// The inputs of the DeleteIntermediateTableAnalysisRule operation.
/// </summary>
public sealed record DeleteIntermediateTableAnalysisRuleRequest
{
    /// <summary>
    /// The unique identifier of the membership that contains the intermediate table.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the intermediate table from which to delete the analysis rule.
    /// </summary>
    public required string IntermediateTableIdentifier { get; init; }

    /// <summary>
    /// The type of analysis rule to delete. Currently, only CUSTOM is supported.
    /// </summary>
    public required AnalysisRuleTypeWithoutAggregation AnalysisRuleType { get; init; }
}
