using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Idmappingtables;

/// <summary>
/// The inputs of the CreateIdMappingTable operation.
/// </summary>
public sealed record CreateIdMappingTableRequest
{
    /// <summary>
    /// The unique identifier of the membership that contains the ID mapping table.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsIdmappingtablesRequest? Body { get; init; }
}
