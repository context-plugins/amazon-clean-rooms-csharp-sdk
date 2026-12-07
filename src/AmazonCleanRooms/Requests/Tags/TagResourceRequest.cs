using AmazonCleanRooms.Models;

namespace AmazonCleanRooms.Requests.Tags;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) associated with the resource you want to tag.
    /// </summary>
    public required string ResourceArn { get; init; }

    public ListTagsForResourceOutput? Body { get; init; }
}
