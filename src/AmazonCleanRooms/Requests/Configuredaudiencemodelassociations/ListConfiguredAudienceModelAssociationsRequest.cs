namespace AmazonCleanRooms.Requests.Configuredaudiencemodelassociations;

/// <summary>
/// The inputs of the ListConfiguredAudienceModelAssociations operation.
/// </summary>
public sealed record ListConfiguredAudienceModelAssociationsRequest
{
    /// <summary>
    /// A unique identifier for a membership that contains the configured audience model associations that you want to retrieve.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results that are returned for an API request call. The service chooses a default number if you don't set one. The service might return a <c>nextToken</c> even if the <c>maxResults</c> value has not been met.
    /// </summary>
    public int? MaxResults { get; init; }
}
