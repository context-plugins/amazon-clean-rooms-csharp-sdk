using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetSchemaAnalysisRule operation.
/// </summary>
public sealed record BatchGetSchemaAnalysisRuleRequest
{
    /// <summary>
    /// The unique identifier of the collaboration that contains the schema analysis rule.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    public CollaborationsBatchSchemaAnalysisRuleRequest? Body { get; init; }
}
