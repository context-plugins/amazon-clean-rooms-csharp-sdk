using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;
using AmazonCleanRooms.Models.Enums;

namespace AmazonCleanRooms.Models;

public record DifferentialPrivacyPrivacyBudgetAggregation
{
    /// <summary>
    /// The different types of aggregation functions that you can perform.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeDifferentialPrivacyPrivacyBudgetAggregation Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of aggregation functions that you can perform with the given privacy budget.
    /// </summary>
    [JsonPropertyName("maxCount")]
    public required int MaxCount { get; init; }

    /// <summary>
    /// The remaining number of aggregation functions that can be run with the available privacy budget.
    /// </summary>
    [JsonPropertyName("remainingCount")]
    public required int RemainingCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
