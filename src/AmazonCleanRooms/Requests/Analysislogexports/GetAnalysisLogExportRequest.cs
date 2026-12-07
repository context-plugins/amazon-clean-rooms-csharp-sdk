namespace AmazonCleanRooms.Requests.Analysislogexports;

/// <summary>
/// The inputs of the GetAnalysisLogExport operation.
/// </summary>
public sealed record GetAnalysisLogExportRequest
{
    /// <summary>
    /// A unique identifier for the membership that the analysis log export belongs to. Currently accepts the membership ID.
    /// </summary>
    public required string MembershipIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the analysis log export to retrieve.
    /// </summary>
    public required string AnalysisLogExportIdentifier { get; init; }
}
