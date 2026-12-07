using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.ConfiguredTables;

/// <summary>
/// The inputs of the CreateConfiguredTable operation.
/// </summary>
public sealed record CreateConfiguredTableRequest
{
    public ConfiguredTablesRequest? Body { get; init; }
}
