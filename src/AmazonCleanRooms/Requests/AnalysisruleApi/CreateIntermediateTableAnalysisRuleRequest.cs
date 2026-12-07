using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.AnalysisruleApi;

/// <summary>
/// The inputs of the CreateIntermediateTableAnalysisRule operation.
/// </summary>
public sealed record CreateIntermediateTableAnalysisRuleRequest
{
    /// <summary>
    /// The unique identifier of the membership that contains the intermediate table.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the intermediate table for which to create the analysis rule.
    /// </summary>
    public required string IntermediateTableIdentifier { get; init; }

    public MembershipsIntermediateTablesAnalysisRuleRequest? Body { get; init; }
}
