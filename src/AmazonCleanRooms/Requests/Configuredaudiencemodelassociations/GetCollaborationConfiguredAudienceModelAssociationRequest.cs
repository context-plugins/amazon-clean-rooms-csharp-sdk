namespace AmazonCleanRooms.Requests.Configuredaudiencemodelassociations;

/// <summary>
/// The inputs of the GetCollaborationConfiguredAudienceModelAssociation operation.
/// </summary>
public sealed record GetCollaborationConfiguredAudienceModelAssociationRequest
{
    /// <summary>
    /// A unique identifier for the collaboration that the configured audience model association belongs to. Accepts a collaboration ID.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    /// <summary>
    /// A unique identifier for the configured audience model association that you want to retrieve.
    /// </summary>
    public required string ConfiguredAudienceModelAssociationIdentifier { get; init; }
}
