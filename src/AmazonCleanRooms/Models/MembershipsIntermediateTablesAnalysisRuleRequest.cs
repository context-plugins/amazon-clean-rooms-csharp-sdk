using System;
using System.Text.Json.Serialization;
using AmazonCleanRooms.Core.Models;

namespace AmazonCleanRooms.Models;

public record MembershipsIntermediateTablesAnalysisRuleRequest
{
    /// <summary>
    /// The type of analysis rule to create. Currently, only CUSTOM is supported.
    /// </summary>
    [JsonPropertyName("analysisRuleType")]
    public string AnalysisRuleType { get; } = "CUSTOM";

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("analysisRulePolicy")]
    public required IntermediateTableAnalysisRulePolicy AnalysisRulePolicy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
