using System.Collections.Generic;

namespace AmazonCleanRooms.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) associated with the resource you want to remove the tag from.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// A list of key names of tags to be removed.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
