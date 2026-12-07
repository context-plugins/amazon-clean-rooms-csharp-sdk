using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Operations;

/// <summary>
/// The inputs of the PreviewPrivacyImpact operation.
/// </summary>
public sealed record PreviewPrivacyImpactRequest
{
    /// <summary>
    /// A unique identifier for one of your memberships for a collaboration. Accepts a membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsPreviewprivacyimpactRequest? Body { get; init; }
}
