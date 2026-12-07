namespace AmazonCleanRooms.Requests.Configuredaudiencemodelassociations;

/// <summary>
/// The inputs of the DeleteConfiguredAudienceModelAssociation operation.
/// </summary>
public sealed record DeleteConfiguredAudienceModelAssociationRequest
{
    /// <summary>
    /// A unique identifier of the configured audience model association that you want to delete.
    /// </summary>
    public required string ConfiguredAudienceModelAssociationIdentifier { get; init; }

    /// <summary>
    /// A unique identifier of the membership that contains the audience model association that you want to delete.
    /// </summary>
    public required string MembershipIdentifier { get; init; }
}
