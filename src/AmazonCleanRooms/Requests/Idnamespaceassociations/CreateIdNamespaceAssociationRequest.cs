using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Idnamespaceassociations;

/// <summary>
/// The inputs of the CreateIdNamespaceAssociation operation.
/// </summary>
public sealed record CreateIdNamespaceAssociationRequest
{
    /// <summary>
    /// The unique identifier of the membership that contains the ID namespace association.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsIdnamespaceassociationsRequest? Body { get; init; }
}
