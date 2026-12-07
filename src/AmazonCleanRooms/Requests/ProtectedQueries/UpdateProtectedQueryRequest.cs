using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.ProtectedQueries;

/// <summary>
/// The inputs of the UpdateProtectedQuery operation.
/// </summary>
public sealed record UpdateProtectedQueryRequest
{
    /// <summary>
    /// The identifier for a member of a protected query instance.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The identifier for a protected query instance.
    /// </summary>
    public required string ProtectedQueryIdentifier { get; init; }

    public MembershipsProtectedQueriesRequest? Body { get; init; }
}
