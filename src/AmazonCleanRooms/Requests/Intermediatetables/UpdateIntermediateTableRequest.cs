using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Intermediatetables;

/// <summary>
/// The inputs of the UpdateIntermediateTable operation.
/// </summary>
public sealed record UpdateIntermediateTableRequest
{
    /// <summary>
    /// The unique identifier of the intermediate table to update.
    /// </summary>
    public required string IntermediateTableIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the membership that contains the intermediate table.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsIntermediateTablesRequestUpdateIntermediateTable? Body { get; init; }
}
