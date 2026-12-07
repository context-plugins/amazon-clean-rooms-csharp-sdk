namespace AmazonCleanRooms.Requests.Intermediatetables;

/// <summary>
/// The inputs of the ListIntermediateTables operation.
/// </summary>
public sealed record ListIntermediateTablesRequest
{
    /// <summary>
    /// The unique identifier of the membership for which to list intermediate tables.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results that are returned for an API request call. The service chooses a default number if you don't set one. The service might return a nextToken even if the maxResults value has not been met.
    /// </summary>
    public int? MaxResults { get; init; }
}
