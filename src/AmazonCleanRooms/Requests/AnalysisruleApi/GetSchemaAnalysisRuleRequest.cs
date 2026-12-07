using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Requests.AnalysisruleApi;

/// <summary>
/// The inputs of the GetSchemaAnalysisRule operation.
/// </summary>
public sealed record GetSchemaAnalysisRuleRequest
{
    /// <summary>
    /// A unique identifier for the collaboration that the schema belongs to. Currently accepts a collaboration ID.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    /// <summary>
    /// The name of the schema to retrieve the analysis rule for.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The type of the schema analysis rule to retrieve. Schema analysis rules are uniquely identified by a combination of the collaboration, the schema name, and their type.
    /// </summary>
    public required TypeGetSchemaAnalysisRule Type { get; init; }
}
