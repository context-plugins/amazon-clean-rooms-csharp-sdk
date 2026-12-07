using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.ProtectedQueries;

/// <summary>
/// The inputs of the StartProtectedQuery operation.
/// </summary>
public sealed record StartProtectedQueryRequest
{
    /// <summary>
    /// A unique identifier for the membership to run this query against. Currently accepts a membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsProtectedQueriesRequestStartProtectedQuery? Body { get; init; }
}
