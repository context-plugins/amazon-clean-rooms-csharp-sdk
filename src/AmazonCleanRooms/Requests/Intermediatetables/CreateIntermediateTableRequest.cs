using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Intermediatetables;

/// <summary>
/// The inputs of the CreateIntermediateTable operation.
/// </summary>
public sealed record CreateIntermediateTableRequest
{
    /// <summary>
    /// The unique identifier of the membership where the intermediate table is created.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsIntermediateTablesRequest? Body { get; init; }
}
