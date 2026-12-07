using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Operations;

/// <summary>
/// The inputs of the PopulateIntermediateTable operation.
/// </summary>
public sealed record PopulateIntermediateTableRequest
{
    /// <summary>
    /// The unique identifier of the intermediate table to populate.
    /// </summary>
    public required string IntermediateTableIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the membership that contains the intermediate table.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsIntermediateTablesPopulateRequest? Body { get; init; }
}
