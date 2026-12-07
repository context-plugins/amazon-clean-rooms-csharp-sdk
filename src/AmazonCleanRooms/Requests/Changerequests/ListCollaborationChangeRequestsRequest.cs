using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Requests.Changerequests;

/// <summary>
/// The inputs of the ListCollaborationChangeRequests operation.
/// </summary>
public sealed record ListCollaborationChangeRequestsRequest
{
    /// <summary>
    /// The identifier of the collaboration that the change request is made against.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    /// <summary>
    /// A filter to only return change requests with the specified status.
    /// </summary>
    public StatusListCollaborationChangeRequests? Status { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results that are returned for an API request call.
    /// </summary>
    public int? MaxResults { get; init; }
}
