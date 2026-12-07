namespace AmazonCleanRooms.Requests.Memberships;

/// <summary>
/// The inputs of the DeleteMembership operation.
/// </summary>
public sealed record DeleteMembershipRequest
{
    /// <summary>
    /// The identifier for a membership resource.
    /// </summary>
    public required string MembershipIdentifier { get; init; }
}
