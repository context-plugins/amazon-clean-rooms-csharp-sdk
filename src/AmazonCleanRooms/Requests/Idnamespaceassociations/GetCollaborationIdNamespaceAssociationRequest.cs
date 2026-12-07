namespace AmazonCleanRooms.Requests.Idnamespaceassociations;

/// <summary>
/// The inputs of the GetCollaborationIdNamespaceAssociation operation.
/// </summary>
public sealed record GetCollaborationIdNamespaceAssociationRequest
{
    /// <summary>
    /// The unique identifier of the collaboration that contains the ID namespace association that you want to retrieve.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the ID namespace association that you want to retrieve.
    /// </summary>
    public required string IdNamespaceAssociationIdentifier { get; init; }
}
