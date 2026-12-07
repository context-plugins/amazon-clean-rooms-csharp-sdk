namespace AmazonCleanRooms.Requests.Collaborations;

/// <summary>
/// The inputs of the GetCollaboration operation.
/// </summary>
public sealed record GetCollaborationRequest
{
    /// <summary>
    /// The identifier for the collaboration.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }
}
