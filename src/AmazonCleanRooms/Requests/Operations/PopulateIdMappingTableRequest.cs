using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Operations;

/// <summary>
/// The inputs of the PopulateIdMappingTable operation.
/// </summary>
public sealed record PopulateIdMappingTableRequest
{
    /// <summary>
    /// The unique identifier of the ID mapping table that you want to populate.
    /// </summary>
    public required string IdMappingTableIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the membership that contains the ID mapping table that you want to populate.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsIdmappingtablesPopulateRequest? Body { get; init; }
}
