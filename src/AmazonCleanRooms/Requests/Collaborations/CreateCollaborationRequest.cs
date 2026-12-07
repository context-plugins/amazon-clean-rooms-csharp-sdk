using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Collaborations;

/// <summary>
/// The inputs of the CreateCollaboration operation.
/// </summary>
public sealed record CreateCollaborationRequest
{
    public CollaborationsRequest? Body { get; init; }
}
