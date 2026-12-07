using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Requests.Operations;

/// <summary>
/// The inputs of the ListSchemas operation.
/// </summary>
public sealed record ListSchemasRequest
{
    /// <summary>
    /// A unique identifier for the collaboration that the schema belongs to. Currently accepts a collaboration ID.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    /// <summary>
    /// If present, filter schemas by schema type.
    /// </summary>
    public SchemaType? SchemaType { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results that are returned for an API request call. The service chooses a default number if you don't set one. The service might return a <c>nextToken</c> even if the <c>maxResults</c> value has not been met.
    /// </summary>
    public int? MaxResults { get; init; }
}
