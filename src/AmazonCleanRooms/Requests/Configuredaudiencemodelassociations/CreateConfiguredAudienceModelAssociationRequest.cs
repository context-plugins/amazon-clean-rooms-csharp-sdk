using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Configuredaudiencemodelassociations;

/// <summary>
/// The inputs of the CreateConfiguredAudienceModelAssociation operation.
/// </summary>
public sealed record CreateConfiguredAudienceModelAssociationRequest
{
    /// <summary>
    /// A unique identifier for one of your memberships for a collaboration. The configured audience model is associated to the collaboration that this membership belongs to. Accepts a membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsConfiguredaudiencemodelassociationsRequest? Body { get; init; }
}
