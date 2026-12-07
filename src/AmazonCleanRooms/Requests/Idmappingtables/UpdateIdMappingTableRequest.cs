using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Idmappingtables;

/// <summary>
/// The inputs of the UpdateIdMappingTable operation.
/// </summary>
public sealed record UpdateIdMappingTableRequest
{
    /// <summary>
    /// The unique identifier of the ID mapping table that you want to update.
    /// </summary>
    public required string IdMappingTableIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the membership that contains the ID mapping table that you want to update.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsIdmappingtablesRequestUpdateIdMappingTable? Body { get; init; }
}
