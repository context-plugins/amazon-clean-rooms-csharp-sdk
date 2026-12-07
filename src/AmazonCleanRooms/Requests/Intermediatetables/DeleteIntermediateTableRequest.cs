namespace AmazonCleanRooms.Requests.Intermediatetables;

/// <summary>
/// The inputs of the DeleteIntermediateTable operation.
/// </summary>
public sealed record DeleteIntermediateTableRequest
{
    /// <summary>
    /// The unique identifier of the membership that contains the intermediate table.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the intermediate table to delete.
    /// </summary>
    public required string IntermediateTableIdentifier { get; init; }
}
