namespace AmazonCleanRooms.Requests.Operations;

/// <summary>
/// The inputs of the GetSchema operation.
/// </summary>
public sealed record GetSchemaRequest
{
    /// <summary>
    /// A unique identifier for the collaboration that the schema belongs to. Currently accepts a collaboration ID.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    /// <summary>
    /// The name of the relation to retrieve the schema for.
    /// </summary>
    public required string Name { get; init; }
}
