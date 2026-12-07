using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Collaborations;

/// <summary>
/// The inputs of the UpdateCollaboration operation.
/// </summary>
public sealed record UpdateCollaborationRequest
{
    /// <summary>
    /// The identifier for the collaboration.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    public CollaborationsRequestUpdateCollaboration? Body { get; init; }
}
