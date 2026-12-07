namespace AmazonCleanRooms.Requests.Operations;

/// <summary>
/// The inputs of the DeleteMember operation.
/// </summary>
public sealed record DeleteMemberRequest
{
    /// <summary>
    /// The unique identifier for the associated collaboration.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    /// <summary>
    /// The account ID of the member to remove.
    /// </summary>
    public required string AccountId { get; init; }
}
