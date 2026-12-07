namespace AmazonCleanRooms.Requests.Collaborations;

/// <summary>
/// The inputs of the DeleteCollaboration operation.
/// </summary>
public sealed record DeleteCollaborationRequest
{
    /// <summary>
    /// The identifier for the collaboration.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }
}
