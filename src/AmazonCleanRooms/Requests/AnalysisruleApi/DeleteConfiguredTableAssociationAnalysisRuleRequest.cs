using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Requests.AnalysisruleApi;

/// <summary>
/// The inputs of the DeleteConfiguredTableAssociationAnalysisRule operation.
/// </summary>
public sealed record DeleteConfiguredTableAssociationAnalysisRuleRequest
{
    /// <summary>
    /// A unique identifier for the membership that the configured table association belongs to. Currently accepts the membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The identiﬁer for the conﬁgured table association that's related to the analysis rule that you want to delete.
    /// </summary>
    public required string ConfiguredTableAssociationIdentifier { get; init; }

    /// <summary>
    /// The type of the analysis rule that you want to delete.
    /// </summary>
    public required AnalysisRuleTypeVariantUrhsjb AnalysisRuleType { get; init; }
}
