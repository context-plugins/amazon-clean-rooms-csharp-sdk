namespace AmazonCleanRooms.Requests.Privacybudgettemplates;

/// <summary>
/// The inputs of the DeletePrivacyBudgetTemplate operation.
/// </summary>
public sealed record DeletePrivacyBudgetTemplateRequest
{
    /// <summary>
    /// A unique identifier for one of your memberships for a collaboration. The privacy budget template is deleted from the collaboration that this membership belongs to. Accepts a membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// A unique identifier for your privacy budget template.
    /// </summary>
    public required string PrivacyBudgetTemplateIdentifier { get; init; }
}
