using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Requests.AnalysisruleApi;

/// <summary>
/// The inputs of the GetConfiguredTableAssociationAnalysisRule operation.
/// </summary>
public sealed record GetConfiguredTableAssociationAnalysisRuleRequest
{
    /// <summary>
    /// A unique identifier for the membership that the configured table association belongs to. Currently accepts the membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The identiﬁer for the conﬁgured table association that's related to the analysis rule.
    /// </summary>
    public required string ConfiguredTableAssociationIdentifier { get; init; }

    /// <summary>
    /// The type of analysis rule that you want to retrieve.
    /// </summary>
    public required AnalysisRuleTypeVariantUrhsjb AnalysisRuleType { get; init; }
}
