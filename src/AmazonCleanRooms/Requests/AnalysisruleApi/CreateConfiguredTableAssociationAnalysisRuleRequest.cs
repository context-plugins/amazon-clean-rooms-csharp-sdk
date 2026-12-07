using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.AnalysisruleApi;

/// <summary>
/// The inputs of the CreateConfiguredTableAssociationAnalysisRule operation.
/// </summary>
public sealed record CreateConfiguredTableAssociationAnalysisRuleRequest
{
    /// <summary>
    /// A unique identifier for the membership that the configured table association belongs to. Currently accepts the membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The unique ID for the configured table association. Currently accepts the configured table association ID.
    /// </summary>
    public required string ConfiguredTableAssociationIdentifier { get; init; }

    public MembershipsConfiguredTableAssociationsAnalysisRuleRequest? Body { get; init; }
}
