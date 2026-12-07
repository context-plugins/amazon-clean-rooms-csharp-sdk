using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Configuredtableassociations;

/// <summary>
/// The inputs of the UpdateConfiguredTableAssociation operation.
/// </summary>
public sealed record UpdateConfiguredTableAssociationRequest
{
    /// <summary>
    /// The unique identifier for the configured table association to update. Currently accepts the configured table association ID.
    /// </summary>
    public required string ConfiguredTableAssociationIdentifier { get; init; }

    /// <summary>
    /// The unique ID for the membership that the configured table association belongs to.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsConfiguredTableAssociationsRequestUpdateConfiguredTableAssociation? Body { get; init; }
}
