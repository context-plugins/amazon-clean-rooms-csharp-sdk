using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Operations;

/// <summary>
/// The inputs of the DisallowIntermediateTable operation.
/// </summary>
public sealed record DisallowIntermediateTableRequest
{
    /// <summary>
    /// The unique identifier of the membership that contains the intermediate table to disallow.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsDisallowIntermediateTableRequest? Body { get; init; }
}
