using AmazonCleanRooms.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Requests.AnalysisruleApi;

/// <summary>
/// The inputs of the UpdateConfiguredTableAssociationAnalysisRule operation.
/// </summary>
public sealed record UpdateConfiguredTableAssociationAnalysisRuleRequest
{
    /// <summary>
    /// A unique identifier for the membership that the configured table association belongs to. Currently accepts the membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The identifier for the configured table association to update.
    /// </summary>
    public required string ConfiguredTableAssociationIdentifier { get; init; }

    /// <summary>
    /// The analysis rule type that you want to update.
    /// </summary>
    public required AnalysisRuleTypeVariantUrhsjb AnalysisRuleType { get; init; }

    public MembershipsConfiguredTableAssociationsAnalysisRuleAnalysisRuleTypeRequest? Body { get; init; }
}
