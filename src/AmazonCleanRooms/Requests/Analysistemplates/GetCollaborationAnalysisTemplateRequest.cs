namespace AmazonCleanRooms.Requests.Analysistemplates;

/// <summary>
/// The inputs of the GetCollaborationAnalysisTemplate operation.
/// </summary>
public sealed record GetCollaborationAnalysisTemplateRequest
{
    /// <summary>
    /// A unique identifier for the collaboration that the analysis templates belong to. Currently accepts collaboration ID.
    /// </summary>
    public required string CollaborationIdentifier { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) associated with the analysis template within a collaboration.
    /// </summary>
    public required string AnalysisTemplateArn { get; init; }
}
