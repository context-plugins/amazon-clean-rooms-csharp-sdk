namespace AmazonCleanRooms.Requests.Memberships;

/// <summary>
/// The inputs of the GetMembership operation.
/// </summary>
public sealed record GetMembershipRequest
{
    /// <summary>
    /// The identifier for a membership resource.
    /// </summary>
    public required string MembershipIdentifier { get; init; }
}
