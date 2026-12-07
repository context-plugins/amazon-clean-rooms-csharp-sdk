using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record OutputColumnThreshold
{
    /// <summary>
    /// The name of the output column that the override applies to. You can specify each column only once.
    /// </summary>
    [JsonPropertyName("outputColumnName")]
    public required string OutputColumnName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The minimum number of distinct identities that each query output group must represent for this column. Specify 0 to exempt the column from the threshold, or a value of 2 or greater to enforce a threshold.
    /// </summary>
    [JsonPropertyName("minimumIdentityCount")]
    public required int MinimumIdentityCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
