using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Analysislogexports;

/// <summary>
/// The inputs of the StartAnalysisLogExport operation.
/// </summary>
public sealed record StartAnalysisLogExportRequest
{
    /// <summary>
    /// A unique identifier for the membership to export the analysis logs for. Currently accepts a membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    public MembershipsAnalysislogexportsRequest? Body { get; init; }
}
