using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Analysistemplates;

/// <summary>
/// The inputs of the UpdateAnalysisTemplate operation.
/// </summary>
public sealed record UpdateAnalysisTemplateRequest
{
    /// <summary>
    /// The identifier for a membership resource.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The identifier for the analysis template resource.
    /// </summary>
    public required string AnalysisTemplateIdentifier { get; init; }

    public MembershipsAnalysistemplatesRequestUpdateAnalysisTemplate? Body { get; init; }
}
