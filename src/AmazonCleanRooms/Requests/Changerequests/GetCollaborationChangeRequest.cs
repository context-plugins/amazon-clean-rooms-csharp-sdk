namespace AmazonCleanRooms.Requests.Changerequests;

/// <summary>
/// The inputs of the GetCollaborationChangeRequest operation.
/// </summary>
public sealed record GetCollaborationChangeRequest
{
    /// <summary>
    /// The identifier of the collaboration that the change request is made against.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    /// <summary>
    /// A unique identifier for the change request to retrieve.
    /// </summary>
    public required string ChangeRequestIdentifier { get; init; }
}
