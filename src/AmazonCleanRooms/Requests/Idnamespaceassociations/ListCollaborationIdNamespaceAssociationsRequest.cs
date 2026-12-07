namespace AmazonCleanRooms.Requests.Idnamespaceassociations;

/// <summary>
/// The inputs of the ListCollaborationIdNamespaceAssociations operation.
/// </summary>
public sealed record ListCollaborationIdNamespaceAssociationsRequest
{
    /// <summary>
    /// The unique identifier of the collaboration that contains the ID namespace associations that you want to retrieve.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum size of the results that is returned per call. Service chooses a default if it has not been set. Service may return a nextToken even if the maximum results has not been met.&amp;gt;
    /// </summary>
    public int? MaxResults { get; init; }
}
