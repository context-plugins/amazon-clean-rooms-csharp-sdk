using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record MlSyntheticDataParameters
{
    /// <summary>
    /// The epsilon value for differential privacy when generating synthetic data. Lower values provide stronger privacy guarantees but may reduce data utility.
    /// </summary>
    [JsonPropertyName("epsilon")]
    public required double Epsilon { get; init; }

    /// <summary>
    /// The maximum acceptable score for membership inference attack vulnerability. Synthetic data generation fails if the score for the resulting data exceeds this threshold.
    /// </summary>
    [JsonPropertyName("maxMembershipInferenceAttackScore")]
    public required double MaxMembershipInferenceAttackScore { get; init; }

    [JsonPropertyName("columnClassification")]
    public required ColumnClassificationDetails ColumnClassification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
