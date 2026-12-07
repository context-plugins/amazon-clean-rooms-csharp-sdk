using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Memberships;

/// <summary>
/// The inputs of the UpdateMembership operation.
/// </summary>
public sealed record UpdateMembershipRequest
{
    /// <summary>
    /// The unique identifier of the membership.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsRequestUpdateMembership? Body { get; init; }
}
