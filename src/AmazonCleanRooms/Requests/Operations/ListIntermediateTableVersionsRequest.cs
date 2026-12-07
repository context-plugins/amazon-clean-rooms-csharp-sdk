namespace AmazonCleanRooms.Requests.Operations;

/// <summary>
/// The inputs of the ListIntermediateTableVersions operation.
/// </summary>
public sealed record ListIntermediateTableVersionsRequest
{
    /// <summary>
    /// The unique identifier of the membership that contains the intermediate table.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the intermediate table for which to list versions.
    /// </summary>
    public required string IntermediateTableIdentifier { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results that are returned for an API request call. The service chooses a default number if you don't set one. The service might return a nextToken even if the maxResults value has not been met.
    /// </summary>
    public int? MaxResults { get; init; }
}
