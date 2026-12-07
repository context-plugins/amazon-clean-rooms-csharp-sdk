using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Analysistemplates;

/// <summary>
/// The inputs of the CreateAnalysisTemplate operation.
/// </summary>
public sealed record CreateAnalysisTemplateRequest
{
    /// <summary>
    /// The identifier for a membership resource.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsAnalysistemplatesRequest? Body { get; init; }
}
