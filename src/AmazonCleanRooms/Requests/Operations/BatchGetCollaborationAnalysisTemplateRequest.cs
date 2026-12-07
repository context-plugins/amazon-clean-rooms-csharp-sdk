using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetCollaborationAnalysisTemplate operation.
/// </summary>
public sealed record BatchGetCollaborationAnalysisTemplateRequest
{
    /// <summary>
    /// A unique identifier for the collaboration that the analysis templates belong to. Currently accepts collaboration ID.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    public CollaborationsBatchAnalysistemplatesRequest? Body { get; init; }
}
