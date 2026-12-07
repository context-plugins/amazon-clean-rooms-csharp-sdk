namespace AmazonCleanRooms.Requests.Privacybudgettemplates;

/// <summary>
/// The inputs of the GetCollaborationPrivacyBudgetTemplate operation.
/// </summary>
public sealed record GetCollaborationPrivacyBudgetTemplateRequest
{
    /// <summary>
    /// A unique identifier for one of your collaborations.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    /// <summary>
    /// A unique identifier for one of your privacy budget templates.
    /// </summary>
    public required string PrivacyBudgetTemplateIdentifier { get; init; }
}
