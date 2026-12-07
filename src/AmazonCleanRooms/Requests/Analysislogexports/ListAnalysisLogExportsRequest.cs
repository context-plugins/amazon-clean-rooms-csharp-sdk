using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Requests.Analysislogexports;

/// <summary>
/// The inputs of the ListAnalysisLogExports operation.
/// </summary>
public sealed record ListAnalysisLogExportsRequest
{
    /// <summary>
    /// A unique identifier for the membership to list analysis log exports for. Currently accepts the membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// A filter on the unique identifier of the protected query that the analysis logs were exported for.
    /// </summary>
    public string? AnalysisIdentifier { get; init; }

    /// <summary>
    /// A filter on the status of the analysis log export.
    /// </summary>
    public StatusListAnalysisLogExports? Status { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results that are returned for an API request call. The service chooses a default number if you don't set one. The service might return a nextToken even if the maxResults value has not been met.
    /// </summary>
    public int? MaxResults { get; init; }
}
