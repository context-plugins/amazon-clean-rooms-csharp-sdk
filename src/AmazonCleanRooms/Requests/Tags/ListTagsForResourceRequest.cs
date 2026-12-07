namespace AmazonCleanRooms.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) associated with the resource you want to list tags on.
    /// </summary>
    public required string ResourceArn { get; init; }
}
