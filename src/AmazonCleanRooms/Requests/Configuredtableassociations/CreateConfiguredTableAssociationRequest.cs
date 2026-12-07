using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Configuredtableassociations;

/// <summary>
/// The inputs of the CreateConfiguredTableAssociation operation.
/// </summary>
public sealed record CreateConfiguredTableAssociationRequest
{
    /// <summary>
    /// A unique identifier for one of your memberships for a collaboration. The configured table is associated to the collaboration that this membership belongs to. Currently accepts a membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsConfiguredTableAssociationsRequest? Body { get; init; }
}
