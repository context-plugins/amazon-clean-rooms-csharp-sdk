namespace AmazonCleanRooms.Requests.Idnamespaceassociations;

/// <summary>
/// The inputs of the GetIdNamespaceAssociation operation.
/// </summary>
public sealed record GetIdNamespaceAssociationRequest
{
    /// <summary>
    /// The unique identifier of the ID namespace association that you want to retrieve.
    /// </summary>
    public required string IdNamespaceAssociationIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the membership that contains the ID namespace association that you want to retrieve.
    /// </summary>
    public required string MembershipIdentifier { get; init; }
}
