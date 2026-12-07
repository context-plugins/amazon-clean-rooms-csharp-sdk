namespace AmazonCleanRooms.Requests.Idmappingtables;

/// <summary>
/// The inputs of the ListIdMappingTables operation.
/// </summary>
public sealed record ListIdMappingTablesRequest
{
    /// <summary>
    /// The unique identifier of the membership that contains the ID mapping tables that you want to view.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum size of the results that is returned per call. Service chooses a default if it has not been set. Service may return a nextToken even if the maximum results has not been met.
    /// </summary>
    public int? MaxResults { get; init; }
}
