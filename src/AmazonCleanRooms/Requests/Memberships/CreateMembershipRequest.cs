using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Memberships;

/// <summary>
/// The inputs of the CreateMembership operation.
/// </summary>
public sealed record CreateMembershipRequest
{
    public MembershipsRequest? Body { get; init; }
}
