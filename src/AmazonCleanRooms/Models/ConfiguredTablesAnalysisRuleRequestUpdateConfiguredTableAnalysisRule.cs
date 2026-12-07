using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record ConfiguredTablesAnalysisRuleRequestUpdateConfiguredTableAnalysisRule
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("analysisRulePolicy")]
    public required ConfiguredTableAnalysisRulePolicy AnalysisRulePolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
