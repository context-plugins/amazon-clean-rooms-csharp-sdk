namespace AmazonCleanRooms.Requests.ConfiguredTables;

/// <summary>
/// The inputs of the GetConfiguredTable operation.
/// </summary>
public sealed record GetConfiguredTableRequest
{
    /// <summary>
    /// The unique ID for the configured table to retrieve.
    /// </summary>
    public required string ConfiguredTableIdentifier { get; init; }
}
