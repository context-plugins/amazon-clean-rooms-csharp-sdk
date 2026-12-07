using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Requests.Operations;

/// <summary>
/// The inputs of the ListCollaborationPrivacyBudgets operation.
/// </summary>
public sealed record ListCollaborationPrivacyBudgetsRequest
{
    /// <summary>
    /// A unique identifier for one of your collaborations.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    /// <summary>
    /// Specifies the type of the privacy budget.
    /// </summary>
    public required PrivacyBudgetType PrivacyBudgetType { get; init; }

    /// <summary>
    /// The maximum number of results that are returned for an API request call. The service chooses a default number if you don't set one. The service might return a <c>nextToken</c> even if the <c>maxResults</c> value has not been met.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token that's used to fetch the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Configured Table Association (ConfiguredTableAssociation) used to filter privacy budgets.
    /// </summary>
    public string? AccessBudgetResourceArn { get; init; }
}
