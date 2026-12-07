using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record DifferentialPrivacyPreviewAggregation
{
    /// <summary>
    /// The type of aggregation function.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeDifferentialPrivacyPreviewAggregation Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of aggregations that the member who can query can run given the epsilon and noise parameters.
    /// </summary>
    [JsonPropertyName("maxCount")]
    public required int MaxCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
