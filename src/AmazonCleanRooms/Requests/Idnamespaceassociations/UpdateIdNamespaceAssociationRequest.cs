using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Idnamespaceassociations;

/// <summary>
/// The inputs of the UpdateIdNamespaceAssociation operation.
/// </summary>
public sealed record UpdateIdNamespaceAssociationRequest
{
    /// <summary>
    /// The unique identifier of the ID namespace association that you want to update.
    /// </summary>
    public required string IdNamespaceAssociationIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the membership that contains the ID namespace association that you want to update.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsIdnamespaceassociationsRequestUpdateIdNamespaceAssociation? Body { get; init; }
}
