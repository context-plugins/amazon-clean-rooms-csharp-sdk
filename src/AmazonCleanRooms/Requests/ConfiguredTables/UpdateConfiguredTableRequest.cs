using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.ConfiguredTables;

/// <summary>
/// The inputs of the UpdateConfiguredTable operation.
/// </summary>
public sealed record UpdateConfiguredTableRequest
{
    /// <summary>
    /// The identifier for the configured table to update. Currently accepts the configured table ID.
    /// </summary>
    public required string ConfiguredTableIdentifier { get; init; }

    public ConfiguredTablesRequestUpdateConfiguredTable? Body { get; init; }
}
