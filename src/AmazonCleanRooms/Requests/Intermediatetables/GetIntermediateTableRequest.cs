namespace AmazonCleanRooms.Requests.Intermediatetables;

/// <summary>
/// The inputs of the GetIntermediateTable operation.
/// </summary>
public sealed record GetIntermediateTableRequest
{
    /// <summary>
    /// The unique identifier of the intermediate table to retrieve.
    /// </summary>
    public required string IntermediateTableIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the membership that contains the intermediate table.
    /// </summary>
    public required string MembershipIdentifier { get; init; }
}
