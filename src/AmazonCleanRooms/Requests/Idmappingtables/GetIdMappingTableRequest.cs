namespace AmazonCleanRooms.Requests.Idmappingtables;

/// <summary>
/// The inputs of the GetIdMappingTable operation.
/// </summary>
public sealed record GetIdMappingTableRequest
{
    /// <summary>
    /// The unique identifier of the ID mapping table identifier that you want to retrieve.
    /// </summary>
    public required string IdMappingTableIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the membership that contains the ID mapping table that you want to retrieve.
    /// </summary>
    public required string MembershipIdentifier { get; init; }
}
