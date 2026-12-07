using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Requests.Operations;

/// <summary>
/// The inputs of the ListPrivacyBudgets operation.
/// </summary>
public sealed record ListPrivacyBudgetsRequest
{
    /// <summary>
    /// A unique identifier for one of your memberships for a collaboration. The privacy budget is retrieved from the collaboration that this membership belongs to. Accepts a membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The privacy budget type.
    /// </summary>
    public required PrivacyBudgetType PrivacyBudgetType { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results that are returned for an API request call. The service chooses a default number if you don't set one. The service might return a <c>nextToken</c> even if the <c>maxResults</c> value has not been met.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the access budget resource to filter privacy budgets by.
    /// </summary>
    public string? AccessBudgetResourceArn { get; init; }
}
