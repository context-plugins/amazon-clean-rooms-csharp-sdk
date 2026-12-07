namespace AmazonCleanRooms.Requests.ConfiguredTables;

/// <summary>
/// The inputs of the DeleteConfiguredTable operation.
/// </summary>
public sealed record DeleteConfiguredTableRequest
{
    /// <summary>
    /// The unique ID for the configured table to delete.
    /// </summary>
    public required string ConfiguredTableIdentifier { get; init; }
}
