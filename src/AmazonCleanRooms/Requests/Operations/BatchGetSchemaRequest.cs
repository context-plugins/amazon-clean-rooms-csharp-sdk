using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetSchema operation.
/// </summary>
public sealed record BatchGetSchemaRequest
{
    /// <summary>
    /// A unique identifier for the collaboration that the schemas belong to. Currently accepts collaboration ID.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    public CollaborationsBatchSchemaRequest? Body { get; init; }
}
