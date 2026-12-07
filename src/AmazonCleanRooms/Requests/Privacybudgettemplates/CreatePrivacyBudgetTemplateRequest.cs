using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Privacybudgettemplates;

/// <summary>
/// The inputs of the CreatePrivacyBudgetTemplate operation.
/// </summary>
public sealed record CreatePrivacyBudgetTemplateRequest
{
    /// <summary>
    /// A unique identifier for one of your memberships for a collaboration. The privacy budget template is created in the collaboration that this membership belongs to. Accepts a membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsPrivacybudgettemplatesRequest? Body { get; init; }
}
