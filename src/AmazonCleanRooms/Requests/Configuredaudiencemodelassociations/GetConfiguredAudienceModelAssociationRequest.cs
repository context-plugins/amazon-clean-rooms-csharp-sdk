namespace AmazonCleanRooms.Requests.Configuredaudiencemodelassociations;

/// <summary>
/// The inputs of the GetConfiguredAudienceModelAssociation operation.
/// </summary>
public sealed record GetConfiguredAudienceModelAssociationRequest
{
    /// <summary>
    /// A unique identifier for the configured audience model association that you want to retrieve.
    /// </summary>
    public required string ConfiguredAudienceModelAssociationIdentifier { get; init; }

    /// <summary>
    /// A unique identifier for the membership that contains the configured audience model association that you want to retrieve.
    /// </summary>
    public required string MembershipIdentifier { get; init; }
}
