namespace AmazonCleanRooms.Requests.Idmappingtables;

/// <summary>
/// The inputs of the DeleteIdMappingTable operation.
/// </summary>
public sealed record DeleteIdMappingTableRequest
{
    /// <summary>
    /// The unique identifier of the ID mapping table that you want to delete.
    /// </summary>
    public required string IdMappingTableIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the membership that contains the ID mapping table that you want to delete.
    /// </summary>
    public required string MembershipIdentifier { get; init; }
}
