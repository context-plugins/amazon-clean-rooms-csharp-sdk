namespace AmazonCleanRooms.Requests.Configuredtableassociations;

/// <summary>
/// The inputs of the DeleteConfiguredTableAssociation operation.
/// </summary>
public sealed record DeleteConfiguredTableAssociationRequest
{
    /// <summary>
    /// The unique ID for the configured table association to be deleted. Currently accepts the configured table ID.
    /// </summary>
    public required string ConfiguredTableAssociationIdentifier { get; init; }

    /// <summary>
    /// A unique identifier for the membership that the configured table association belongs to. Currently accepts the membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }
}
