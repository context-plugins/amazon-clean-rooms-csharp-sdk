using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Privacybudgettemplates;

/// <summary>
/// The inputs of the UpdatePrivacyBudgetTemplate operation.
/// </summary>
public sealed record UpdatePrivacyBudgetTemplateRequest
{
    /// <summary>
    /// A unique identifier for one of your memberships for a collaboration. The privacy budget template is updated in the collaboration that this membership belongs to. Accepts a membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// A unique identifier for your privacy budget template that you want to update.
    /// </summary>
    public required string PrivacyBudgetTemplateIdentifier { get; init; }

    public MembershipsPrivacybudgettemplatesRequestUpdatePrivacyBudgetTemplate? Body { get; init; }
}
