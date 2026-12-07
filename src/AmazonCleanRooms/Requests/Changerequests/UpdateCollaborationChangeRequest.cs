using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Changerequests;

/// <summary>
/// The inputs of the UpdateCollaborationChangeRequest operation.
/// </summary>
public sealed record UpdateCollaborationChangeRequest
{
    /// <summary>
    /// The unique identifier of the collaboration that contains the change request to be updated.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the specific change request to be updated within the collaboration.
    /// </summary>
    public required string ChangeRequestIdentifier { get; init; }

    public CollaborationsChangeRequestsRequestUpdateCollaborationChangeRequest? Body { get; init; }
}
