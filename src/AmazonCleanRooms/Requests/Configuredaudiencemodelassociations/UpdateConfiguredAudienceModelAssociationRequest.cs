using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Configuredaudiencemodelassociations;

/// <summary>
/// The inputs of the UpdateConfiguredAudienceModelAssociation operation.
/// </summary>
public sealed record UpdateConfiguredAudienceModelAssociationRequest
{
    /// <summary>
    /// A unique identifier for the configured audience model association that you want to update.
    /// </summary>
    public required string ConfiguredAudienceModelAssociationIdentifier { get; init; }

    /// <summary>
    /// A unique identifier of the membership that contains the configured audience model association that you want to update.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsConfiguredaudiencemodelassociationsRequestUpdateConfiguredAudienceModelAssociation? Body { get; init; }
}
