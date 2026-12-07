using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Changerequests;

/// <summary>
/// The inputs of the CreateCollaborationChangeRequest operation.
/// </summary>
public sealed record CreateCollaborationChangeRequest
{
    /// <summary>
    /// The identifier of the collaboration that the change request is made against.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    public CollaborationsChangeRequestsRequest? Body { get; init; }
}
